# Testing Chapter — EduLink Platform (Data & Documentation Guide)

> **Purpose:** This document contains empirical test data, architecture notes, defect findings, coverage tables, and recommended sections for the **Testing** chapter of the EduLink university report/thesis. All automated test counts, execution timings, and code coverage figures below were captured by running the actual `EduLink.UnitTest` and `EduLink.IntegrationTest` suites on **2026-12-28**.
>
> **Note on report writing:** Replace or remove the bracketed guidance callouts (`[What to write: ...]`) and fill in the manual acceptance table timestamps/screenshots when exporting to your final Word/PDF/LaTeX document.

---

## Suggested Chapter Outline

1. **Testing Strategy & Pyramid** — Why EduLink separates pure unit tests, HTTP integration tests, E2E browser tests, and manual exploratory checks.
2. **Test Environment & Tooling** — Exact frameworks, versions, runtime, and database configuration.
3. **Test Suite Composition** — Unit vs. integration breakdown (`[Fact]`, `[Theory]`, `[InlineData]`).
4. **Unit Testing** — Methodology, AAA pattern, class-by-class inventory, and domain/validator scope.
5. **Integration Testing** — `WebApplicationFactory<Program>` pipeline, fixture isolation, and all 28 HTTP test cases.
6. **Test Execution Results & Performance** — Real pass/fail counts, execution timings, and slowest tests.
7. **Defect Discovered During Testing** — Documented parallel-collection race condition in `EduLink.IntegrationTest` with confirmed root cause and fix.
8. **Code Coverage Analysis** — Unit-only, integration-only, and combined coverage **both with and without EF Core generated migrations**.
9. **Coverage Gaps & Limitations** — Honest module matrix (tested vs. untested across API, Frontend, and MediaServer).
10. **Headless Browser Testing (Playwright)** — Should you include it, recommended 7-scenario E2E plan mapped to real EduLink routes, and what to exclude.
11. **Manual / Exploratory Acceptance Testing** — Ready-to-complete template for WebRTC live classrooms, whiteboards, and UX checks.
12. **Security, Build Advisories & Future Work** — Hardcoded test credentials, NuGet vulnerability warnings, Testcontainers, and CI/CD.
13. **Appendix: Reproducible Commands** — Exact commands to regenerate results and HTML coverage reports.

---

## 1. Testing Strategy & Pyramid

`[What to write: Explain that EduLink follows a Clean Architecture backend (.NET 10) paired with a React 19 frontend and a Node.js/mediasoup WebRTC media server. Describe how the testing pyramid prioritizes fast, isolated unit tests at the base, full-stack HTTP integration tests in the middle, and targeted E2E/manual checks at the top.]`

```mermaid
flowchart TB
    Manual["Manual & Exploratory Testing<br/>(WebRTC Live Video, Whiteboard, Cross-Device UX)"]
    E2E["End-to-End Browser Testing — Proposed (Playwright)<br/>(6–7 Critical User Journeys in EduLink.Frontend)"]
    Int["Integration Testing — Implemented (28 cases)<br/>(xUnit + WebApplicationFactory + PostgreSQL)"]
    Unit["Unit Testing — Implemented (333 cases)<br/>(xUnit: Domain Aggregates, Value Objects, Common Models, Validators)"]
    Manual --> E2E --> Int --> Unit
```

### Key Architectural Testing Decisions
- **Zero-mock unit tests:** `EduLink.UnitTest` uses no mocking library (e.g., Moq/NSubstitute) because tests exclusively target deterministic domain logic, value objects, domain events, exception/result models, and FluentValidation rules.
- **Real pipeline integration tests:** `EduLink.IntegrationTest` boots the full ASP.NET Core middleware, routing, authentication, validation, EF Core persistence, and PostgreSQL database via `WebApplicationFactory<Program>` instead of an in-memory database provider—ensuring PostgreSQL-specific behavior and migrations are exercised.
- **Arrange–Act–Assert (AAA):** Applied consistently across both unit and integration test suites.
- **Data-driven testing:** xUnit `[Theory]` + `[InlineData]` parameterizes edge cases (blank/null inputs, boundary lengths, password rules, invalid states) without duplicating test methods.

---

## 2. Test Environment & Tooling

`[What to write: Summarize the hardware/OS environment you ran on plus the table below so reviewers can reproduce your results.]`

| Component | Technology / Version | Source |
|---|---|---|
| Target Framework | `.NET 10.0` (`net10.0`, SDK `10.0.204`) | `.csproj` / build output |
| Test Framework | `xUnit 2.9.3` | Both test `.csproj` files |
| Test Runner Adapter | `xunit.runner.visualstudio 3.1.4` | Both test `.csproj` files |
| Test Host SDK | `Microsoft.NET.Test.Sdk 17.14.1` | Both test `.csproj` files |
| ASP.NET Core Integration Host | `Microsoft.AspNetCore.Mvc.Testing 10.0.10` | `EduLink.IntegrationTest.csproj` |
| Code Coverage Collector | `coverlet.collector 6.0.4` (Cobertura XML) | Both test `.csproj` files |
| Validation Library Under Test | `FluentValidation 12.1.1` | `EduLink.Application.csproj` |
| Integration Database | PostgreSQL (`localhost:5432`, database `eduLinkDb_Test`) | `EduLinkWebApplicationFactory.cs` |
| Mocking Library | None required (pure unit targets) | `EduLink.UnitTest.csproj` |
| CI/CD Automation | None configured (`.github/workflows` not present) | Repository root |
| Frontend Test Framework | None installed (`EduLink.Frontend/package.json`) | `EduLink.Frontend/` |
| Media Server Test Framework | None installed (`EduLink.MediaServer/package.json`) | `Backend/EduLink.MediaServer/` |

### Integration Test Fixture Design
- **Host factory:** `Backend/EduLink/tests/EduLink.IntegrationTest/Infrastructure/EduLinkWebApplicationFactory.cs` subclasses `WebApplicationFactory<Program>`, overrides `ConnectionStrings:DefaultConnection` to `eduLinkDb_Test`, directs logs to the OS temp directory (`Path.GetTempPath()/EduLink.IntegrationTest/logs/edulink-.log`), and sets the environment to `Testing`.
- **Startup behavior:** `Program.cs` (lines 131–134) executes `dbContext.Database.Migrate()` and `DataSeeder.SeedAsync(app.Services)` automatically on startup, ensuring the schema and seeded admin account (`admin@edulink.com`) exist.
- **Test isolation:** Records are created with unique `Guid.NewGuid()` emails and entity titles so tests do not collide on unique constraints.
- **Auth helpers:**
  - `AuthIntegrationTestBase.cs` resolves `UserManager<User>` from the DI container to generate real ASP.NET Identity password-reset tokens without requiring an external SMTP server.
  - `IntegrationTestBase.cs` provides `CreateAuthenticatedClientAsync(role)` to register a fresh user and attach its JWT bearer token to an `HttpClient`.
- **Collections:** Two separate xUnit collections exist (`[Collection("Auth")]` and `[Collection("Integration")]`), each backed by `ICollectionFixture<EduLinkWebApplicationFactory>`. *(See Section 6 for the parallel-execution conflict this currently causes.)*

---

## 3. Test Suite Composition

`[What to write: Distinguish between "test methods" (C# methods decorated with [Fact] or [Theory]) and "runnable test cases" (where each [InlineData] row executes as its own test case in xUnit).]`

| Suite | Project / Location | Test Files | Test Classes | `[Fact]` | `[Theory]` | `[InlineData]` Rows | Test Methods | Runnable Cases | Skipped |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|
| **Unit** | `Backend/EduLink/tests/EduLink.UnitTest` | 24 | 45 | 242 | 31 | 91 | 273 | **333** | 0 |
| **Integration** | `Backend/EduLink/tests/EduLink.IntegrationTest` | 4 *(+3 infra/base, +`GlobalUsings.cs`)* | 4 | 28 | 0 | 0 | 28 | **28** | 0 |
| **Frontend (React 19)** | `EduLink.Frontend` | 0 | 0 | — | — | — | 0 | **0** | — |
| **Media Server (Node/mediasoup)** | `Backend/EduLink.MediaServer` | 0 | 0 | — | — | — | 0 | **0** | — |
| **Total** | | **28** | **49** | **270** | **31** | **91** | **301** | **361** | **0** |

*Note:* No `[MemberData]`, `[ClassData]`, or `Skip =` attributes exist in either suite. Bundled third-party skill tests under `.agents/skills/ui-ux-pro-max-skill/` are excluded from EduLink's test counts.

---

## 4. Test Execution Results & Performance

`[What to write: Present the actual execution results truthfully. Highlight that 100% of unit tests passed in under 1 second of cumulative test execution time, and clearly report both the unfiltered integration run and the isolated Auth run that verified all 28 integration tests pass when not racing at startup.]`

### Summary Table

| Run | Command / Scope | Total | Passed | Failed | Skipped | Pass Rate | Build+Run Wall Time | Test Session (TRX) | Cumulative Test Time | Build Errors / Warnings |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---|
| **Unit Suite** | `EduLink.UnitTest` (full) | 333 | **333** | 0 | 0 | **100.00%** | 36.44 s | 16.28 s | 890.9 ms | 0 errors / 56 warnings |
| **Integration (Unfiltered)** | `EduLink.IntegrationTest` (default parallel) | 28 | **8** | **20** | 0 | **28.57%** | 92.85 s | 70.29 s | 48,370.8 ms | 0 errors / 80 warnings |
| **Integration (Auth Isolated)** | `--filter "FullyQualifiedName~EduLink.IntegrationTest.Auth"` | 20 | **20** | 0 | 0 | **100.00%** | 21 s *(VSTest: 9 s)* | 18.96 s | 9,420.2 ms | `--no-build` |
| **Individual Suite Union** | Unit (333) + Classrooms/Courses (8) + Auth isolated (20) | **361** | **361** | **0** | **0** | **100.00%*** | — | — | — | *\*Requires fixing DEF-001 for single-command green run* |

### Slowest Individual Tests (Performance Observations)
- **Unit tests (top 5):**
  1. `LoginValidatorTests.EmptyEmail_FailsValidation` — `57.4 ms` (JIT/FluentValidation warm-up)
  2. `CreateAnswerValidatorTests.EmptyQuestionId_FailsValidation` — `57.4 ms`
  3. `CreateAssignmentValidatorTests.NonPositiveMaxScore_FailsValidation(-10)` — `38.8 ms`
  4. `RegisterValidatorTests.WeakPassword_FailsValidation("NoSpecial1")` — `33.0 ms`
  5. `GradeSubmissionValidatorTests.BlankFeedback_PassesValidation` — `29.4 ms`
- **Integration tests (cold-start vs. steady-state):**
  - Unfiltered run first test: `ClassroomsControllerIntegrationTests.Delete_ForExistingClassroom_ReturnsNoContent` — **`46,079 ms`** (absorbed first-time `WebApplicationFactory` boot, EF Core `Migrate()`, and `DataSeeder.SeedAsync()`); remaining 7 passing tests averaged **`327 ms`** each (`96.2 ms` to `1,142.7 ms`).
  - Isolated Auth run first test: `PasswordControllerIntegrationTests.ResetPassword_WithBlankToken_ReturnsBadRequest` — **`6,496.3 ms`** (host cold-start against already-migrated DB); remaining 19 tests averaged **`153.9 ms`** each.

---

## 5. Defect Discovered During Testing (DEF-001)

`[What to write: Including a real defect discovered during automated testing—along with its reproduction, stack trace, root-cause confirmation, and recommended fix—strengthens the credibility and academic rigor of a Testing chapter.]`

| Field | Detail |
|---|---|
| **Defect ID** | `DEF-001` |
| **Severity** | Medium (Test Infrastructure / Flaky CI blocker — not an application runtime bug) |
| **Affected Tests** | All 20 tests in `AuthControllerIntegrationTests` (13) and `PasswordControllerIntegrationTests` (7) |
| **Observed Failure (Unfiltered Run)** | `System.InvalidOperationException : The server has not been started or no web application was configured.` thrown in `AuthIntegrationTestBase..ctor` (`AuthIntegrationTestBase.cs:23`) when calling `factory.CreateClient()`. Each test failed in `1 ms`. |
| **Hypothesis & Experiment** | `EduLinkWebApplicationFactory.cs` defines `[Collection("Auth")]` while `IntegrationTestBase.cs` defines `[Collection("Integration")]`. xUnit executes separate collections **in parallel**, instantiating two `WebApplicationFactory<Program>` hosts concurrently against the same `Program` entry point and PostgreSQL database (`eduLinkDb_Test`). Running the Auth collection alone with `--filter "FullyQualifiedName~EduLink.IntegrationTest.Auth"` eliminated the collision and resulted in **20 / 20 Passed in 9 s**. |
| **Status** | Open (documented; source files intentionally not modified during test audit) |
| **Recommended Fix** | Either (a) move `AuthIntegrationTestBase` onto `[Collection("Integration")]` so all 28 tests share a single `EduLinkWebApplicationFactory` instance, or (b) add `[assembly: CollectionBehavior(DisableTestParallelization = true)]` in `GlobalUsings.cs`. Option (a) is preferred because it also halves cold-start overhead. |

---

## 6. Code Coverage Analysis (Coverlet Cobertura XML)

`[What to write: Always explain the difference between "coverage including EF Core Migrations" and "coverage excluding EF Core Migrations". EduLink.Persistence contains 26,321 lines of auto-generated EF Core migration code (94.1% of that assembly), which gets hit simply by calling Database.Migrate() on startup. Reporting only the raw 80.14% figure would be misleading—presenting both figures shows proper analytical judgment.]`

### A. Coverage by Suite & Combined Union

| Assembly | Unit Only (333 tests) | Integration Only (28 tests)¹ | Combined Union (361 tests)¹ | Branch Coverage (Combined)¹,² |
|---|---:|---:|---:|---:|
| `EduLink.Domain` | 1,243 / 2,155 (**57.67%**) | 193 / 2,155 (8.96%) | 1,349 / 2,155 (**62.60%**) | 356 / 684 (**52.05%**) |
| `EduLink.Application` | 363 / 999 (**36.33%**) | 303 / 999 (30.33%) | 502 / 999 (**50.25%**) | 8 / 10 (**80.00%**) |
| `EduLink.API` | *Not referenced* | 509 / 3,100 (**16.42%**) | 509 / 3,100 (**16.42%**) | 41 / 276 (**14.86%**) |
| `EduLink.Infrastructure` | 0 / 2,940 (0.00%) | 519 / 2,940 (**17.65%**) | 519 / 2,940 (**17.65%**) | 57 / 514 (**11.09%**) |
| `EduLink.Persistence` *(excl. migrations)* | *Not referenced* | 789 / 1,645 (**47.96%**) | 789 / 1,645 (**47.96%**) | 9 / 22 (**40.91%**) |
| `EduLink.Persistence` *(incl. migrations)* | *Not referenced* | 26,902 / 27,966 (96.20%) | 26,902 / 27,966 (96.20%) | 9 / 22 (40.91%) |
| **Total (excl. EF Migrations) — Recommended Headline** | **1,606 / 6,094 (26.35%)** | **2,313 / 10,839 (21.34%)** | **3,668 / 10,839 (33.84%)** | **471 / 1,506 (31.27%)** |
| **Total (incl. EF Migrations)** | 1,606 / 6,094 (26.35%) | 28,426 / 37,160 (76.50%) | 29,781 / 37,160 (80.14%) | 471 / 1,506 (31.27%) |

> ¹ Integration and Combined coverage merge the Cobertura XML outputs from the Classrooms/Courses run and the isolated Auth run (deduplicated by `filename + line number`).
> ² Combined branch counts represent a **lower bound** (maximum covered branches observed per line across runs), because Cobertura line attributes do not enumerate individual condition IDs across separate XML reports.

*Per-run raw Coverlet summary (before merging):*
- **Unit (`EduLink.UnitTest`):** `1,606 / 6,094` lines (`26.35%`), `339 / 1,216` branches (`27.87%`)
  - `EduLink.Domain`: `57.67%` lines / `48.39%` branches
  - `EduLink.Application`: `36.33%` lines / `80.00%` branches
  - `EduLink.Infrastructure`: `0.00%` lines / `0.00%` branches
- **Integration Unfiltered (Classrooms + Courses only, Auth failed):** `28,078 / 37,160` lines (`75.55%`), `101 / 1,516` branches (`6.66%`)

### B. `EduLink.Domain` Coverage by Namespace (Unit Suite)

| Namespace | Lines Covered / Valid | Line % | Branches Covered / Valid | Branch % |
|---|---:|---:|---:|---:|
| `SharedKernel` (Value Objects) | 77 / 79 | **97.47%** | 14 / 14 | **100.00%** |
| `Institutions` | 98 / 105 | **93.33%** | 25 / 30 | **83.33%** |
| `Community` | 203 / 226 | **89.82%** | 69 / 84 | **82.14%** |
| `Common` | 28 / 32 | **87.50%** | 0 / 0 | — |
| `Profiles` | 132 / 167 | **79.04%** | 37 / 60 | **61.67%** |
| `Classrooms` | 156 / 212 | **73.58%** | 46 / 78 | **58.97%** |
| `Learning` | 295 / 443 | **66.59%** | 77 / 154 | **50.00%** |
| `Assessments` | 173 / 261 | **66.28%** | 39 / 86 | **45.35%** |
| `Payments` | 81 / 195 | **41.54%** | 24 / 68 | **35.29%** |
| `Admin` | 0 / 59 | 0.00% | 0 / 0 | — |
| `Certificates` | 0 / 60 | 0.00% | 0 / 14 | 0.00% |
| `Enrollments` | 0 / 50 | 0.00% | 0 / 16 | 0.00% |
| `Files` | 0 / 64 | 0.00% | 0 / 18 | 0.00% |
| `Identity` | 0 / 160 | 0.00% | 0 / 48 | 0.00% |
| `Notifications` | 0 / 42 | 0.00% | 0 / 14 | 0.00% |

### C. `EduLink.Application` Coverage by Namespace (Unit Suite)

| Namespace | Lines Covered / Valid | Line % | Branches Covered / Valid | Branch % |
|---|---:|---:|---:|---:|
| `Validators` (12 / 12 validators) | 202 / 202 | **100.00%** | 2 / 2 | **100.00%** |
| `Common` (`Result`, `Error`, `PaginatedList`, Exceptions) | 113 / 186 | **60.75%** | 6 / 6 | **100.00%** |
| `DTOs` (mostly auto-properties) | 48 / 524 | 9.16% | 0 / 2 | 0.00% |
| `Mappings` | 0 / 74 | 0.00% | 0 / 0 | — |
| `DependencyInjection` | 0 / 13 | 0.00% | 0 / 0 | — |

### D. `EduLink.API` Coverage by Area (Combined Integration Runs)

| Area | Lines Covered / Valid | Line % | Notes |
|---|---:|---:|---|
| `Program.cs` (Root startup) | 92 / 96 | **95.83%** | Exercised on host boot |
| `Controllers.Auth` | 67 / 80 | **83.75%** | `AuthController` + `PasswordController` covered; `VerificationController` not covered |
| `Middleware` | 154 / 222 | **69.37%** | Exception handling, auth, logging middleware |
| `Controllers.Classrooms` | 22 / 36 | **61.11%** | Create, GetById (found/404), Delete |
| `Filters` | 34 / 73 | **46.58%** | Validation/filter pipeline |
| `Extensions` | 112 / 272 | **41.18%** | DI/Swagger/Auth setup extensions |
| `Controllers.Courses` | 28 / 560 | **5.00%** | 1 of 7 controllers tested (`CoursesController` CRUD only) |
| `Controllers.Admin` | 0 / 265 | 0.00% | 5 controllers untested |
| `Controllers.Assignments` | 0 / 250 | 0.00% | 2 controllers untested |
| `Controllers.Certificates` | 0 / 147 | 0.00% | 3 controllers untested |
| `Controllers.Community` | 0 / 190 | 0.00% | 4 controllers untested |
| `Controllers.Institutions` | 0 / 188 | 0.00% | 1 controller untested |
| `Controllers.LiveSessions` | 0 / 178 | 0.00% | 2 controllers untested |
| `Controllers.Notifications` | 0 / 40 | 0.00% | 1 controller untested |
| `Controllers.Payments` | 0 / 144 | 0.00% | 2 controllers untested |
| `Controllers.Users` | 0 / 354 | 0.00% | 4 controllers untested |
| `Configurations` | 0 / 5 | 0.00% | — |

### E. `EduLink.Infrastructure` & `EduLink.Persistence` (Combined)

| Assembly / Namespace | Lines Covered / Valid | Line % |
|---|---:|---:|
| `Infrastructure.DependencyInjection` | 39 / 39 | **100.00%** |
| `Infrastructure.Settings` | 9 / 11 | **81.82%** |
| `Infrastructure.BackgroundJobs` | 38 / 138 | 27.54% |
| `Infrastructure.Services` | 433 / 2,645 | 16.37% |
| `Infrastructure.Realtime` (SignalR) | 0 / 107 | 0.00% |
| `Persistence.Configurations` | 627 / 627 | **100.00%** |
| `Persistence.DependencyInjection` | 25 / 25 | **100.00%** |
| `Persistence.Seeds` | 42 / 43 | **97.67%** |
| `Persistence.Context` | 11 / 49 | 22.45% |
| `Persistence.Repositories` | 84 / 901 | 9.32% |
| `Persistence.Migrations` *(auto-generated)* | 26,113 / 26,321 | *99.21% (excluded from headline)* |

---

## 7. Complete Unit Test Inventory (24 Files, 45 Classes, 333 Cases)

| Category | Test File | Test Classes | `[Fact]` | `[Theory]` (`[InlineData]`) | Total Cases | Result | Sum Time |
|---|---|---|---:|---:|---:|---|---:|
| **Common** | `Common/Exceptions/ExceptionTests.cs` | `ConflictExceptionTests` (3), `ForbiddenAccessExceptionTests` (2), `NotFoundExceptionTests` (2), `UnauthorizedExceptionTests` (2), `ValidationExceptionTests` (2) | 11 | 0 | 11 | 11/11 Pass | 42.9 ms |
| **Common** | `Common/Models/PaginatedListTests.cs` | `PaginatedListTests` (8), `PaginationParamsTests` (6) | 14 | 0 | 14 | 14/14 Pass | 10.7 ms |
| **Common** | `Common/Models/ResultTests.cs` | `ResultTests` (5), `ResultGenericTests` (5), `ErrorTests` (3) | 13 | 0 | 13 | 13/13 Pass | 28.0 ms |
| **Domain** | `Domain/Assessments/RubricAndResubmissionTests.cs` | `RubricAndResubmissionTests` | 5 | 0 | 5 | 5/5 Pass | 39.9 ms |
| **Domain** | `Domain/Classrooms/ClassroomTests.cs` | `ClassroomTests` | 10 | 3 (9) | 19 | 19/19 Pass | 28.1 ms |
| **Domain** | `Domain/Classrooms/LiveSessionAttendanceTests.cs` | `LiveSessionAttendanceTests` | 5 | 0 | 5 | 5/5 Pass | 9.4 ms |
| **Domain** | `Domain/Common/BaseEntityTests.cs` | `AuditableEntityTests` (4), `BaseEntityTests` (6), `DomainEventTests` (1), `DomainExceptionTests` (2) | 13 | 0 | 13 | 13/13 Pass | 40.2 ms |
| **Domain** | `Domain/Community/QuestionAnswerTests.cs` | `QuestionTests` (37), `AnswerTests` (11) | 27 | 7 (21) | 48 | 48/48 Pass | 44.5 ms |
| **Domain** | `Domain/Community/ReputationTransactionTests.cs` | `ReputationTransactionTests` | 4 | 0 | 4 | 4/4 Pass | 10.7 ms |
| **Domain** | `Domain/Community/VoteAndCommentTests.cs` | `VoteAndCommentTests` | 6 | 3 (8) | 14 | 14/14 Pass | 25.3 ms |
| **Domain** | `Domain/Institutions/InstitutionLmsTests.cs` | `InstitutionLmsTests` | 3 | 0 | 3 | 3/3 Pass | 15.4 ms |
| **Domain** | `Domain/Institutions/InstitutionTests.cs` | `InstitutionTests` | 9 | 4 (12) | 21 | 21/21 Pass | 21.7 ms |
| **Domain** | `Domain/Learning/CourseTests.cs` | `CourseTests` | 8 | 1 (3) | 11 | 11/11 Pass | 14.7 ms |
| **Domain** | `Domain/Learning/LessonTests.cs` | `LessonTests` | 9 | 1 (3) | 12 | 12/12 Pass | 21.7 ms |
| **Domain** | `Domain/Learning/QuizTests.cs` | `QuizTests` | 3 | 0 | 3 | 3/3 Pass | 15.6 ms |
| **Domain** | `Domain/Learning/SectionTests.cs` | `SectionTests` | 7 | 1 (3) | 10 | 10/10 Pass | 11.7 ms |
| **Domain** | `Domain/Payments/MarketplaceExtrasTests.cs` | `MarketplaceExtrasTests` | 4 | 0 | 4 | 4/4 Pass | 14.8 ms |
| **Domain** | `Domain/Profiles/NetworkTests.cs` | `NetworkTests` | 5 | 0 | 5 | 5/5 Pass | 14.2 ms |
| **Domain** | `Domain/Profiles/UserProfileTests.cs` | `UserProfileTests` | 13 | 0 | 13 | 13/13 Pass | 43.9 ms |
| **Domain** | `Domain/ValueObjects/ValueObjectTests.cs` | `AddressTests` (9), `FileMetadataTests` (7), `MoneyTests` (14) | 16 | 5 (14) | 30 | 30/30 Pass | 32.5 ms |
| **Validators** | `Validators/AssignmentValidatorTests.cs` | `CreateAssignmentValidatorTests` (7), `GradeSubmissionValidatorTests` (6), `SubmitAssignmentValidatorTests` (5) | 16 | 1 (2) | 18 | 18/18 Pass | 121.2 ms |
| **Validators** | `Validators/AuthValidatorTests.cs` | `LoginValidatorTests` (4), `RegisterValidatorTests` (18), `ResetPasswordValidatorTests` (5) | 14 | 4 (13) | 27 | 27/27 Pass | 120.4 ms |
| **Validators** | `Validators/ClassroomCommunityValidatorTests.cs` | `CreateAnswerValidatorTests` (4), `CreateClassroomValidatorTests` (6), `CreateQuestionValidatorTests` (5) | 12 | 1 (3) | 15 | 15/15 Pass | 95.7 ms |
| **Validators** | `Validators/CourseValidatorTests.cs` | `CreateCourseValidatorTests` (8), `PublishCourseValidatorTests` (2), `UpdateCourseValidatorTests` (5) | 15 | 0 | 15 | 15/15 Pass | 67.9 ms |
| **Total** | **24 files** | **45 classes** | **242** | **31 (91)** | **333** | **333/333 Pass** | **890.9 ms** |

---

## 8. Complete Integration Test Inventory (4 Files, 28 Cases)

| ID | Controller / Suite | Endpoint | Test Method | Expected Result | Unfiltered Run | Isolated Auth Run |
|---|---|---|---|---|---|---|
| IT-01 | `AuthController` | `POST /api/auth/register` | `Register_WithValidPayload_ReturnsOkWithTokens` | `200 OK` + JWT & refresh token | Fail (`DEF-001`) | **Pass** |
| IT-02 | `AuthController` | `POST /api/auth/register` | `Register_WithDuplicateEmail_ReturnsBadRequest` | `400 Bad Request` | Fail (`DEF-001`) | **Pass** |
| IT-03 | `AuthController` | `POST /api/auth/register` | `Register_WithInvalidPayload_ReturnsBadRequest` | `400 Bad Request` | Fail (`DEF-001`) | **Pass** |
| IT-04 | `AuthController` | `POST /api/auth/login` | `Login_WithValidCredentials_ReturnsOkWithTokens` | `200 OK` + JWT & refresh token | Fail (`DEF-001`) | **Pass** |
| IT-05 | `AuthController` | `POST /api/auth/login` | `Login_WithWrongPassword_ReturnsUnauthorized` | `401 Unauthorized` | Fail (`DEF-001`) | **Pass** |
| IT-06 | `AuthController` | `POST /api/auth/login` | `Login_WithUnknownEmail_ReturnsUnauthorized` | `401 Unauthorized` | Fail (`DEF-001`) | **Pass** |
| IT-07 | `AuthController` | `POST /api/auth/login` | `Login_WithSeededAdminCredentials_ReturnsOk` | `200 OK` (`Role = Admin`) | Fail (`DEF-001`) | **Pass** |
| IT-08 | `AuthController` | `POST /api/auth/refresh` | `Refresh_WithValidTokens_ReturnsNewTokens` | `200 OK` + rotated refresh token | Fail (`DEF-001`) | **Pass** |
| IT-09 | `AuthController` | `POST /api/auth/refresh` | `Refresh_WithInvalidRefreshToken_ReturnsUnauthorized` | `401 Unauthorized` | Fail (`DEF-001`) | **Pass** |
| IT-10 | `AuthController` | `POST /api/auth/refresh` | `Refresh_WithReusedRefreshToken_ReturnsUnauthorized` | `401 Unauthorized` (rotation enforced) | Fail (`DEF-001`) | **Pass** |
| IT-11 | `AuthController` | `POST /api/auth/logout` | `Logout_WithoutToken_ReturnsUnauthorized` | `401 Unauthorized` | Fail (`DEF-001`) | **Pass** |
| IT-12 | `AuthController` | `POST /api/auth/logout` | `Logout_WithValidToken_ReturnsOk` | `200 OK` | Fail (`DEF-001`) | **Pass** |
| IT-13 | `AuthController` | `POST /api/auth/logout` | `Logout_RevokesRefreshToken` | `200 OK`, then refresh `401` | Fail (`DEF-001`) | **Pass** |
| IT-14 | `PasswordController` | `POST /api/password/forgot` | `ForgotPassword_WithExistingUser_ReturnsOk` | `200 OK` | Fail (`DEF-001`) | **Pass** |
| IT-15 | `PasswordController` | `POST /api/password/forgot` | `ForgotPassword_WithUnknownEmail_StillReturnsOk` | `200 OK` (anti-enumeration) | Fail (`DEF-001`) | **Pass** |
| IT-16 | `PasswordController` | `POST /api/password/forgot` | `ForgotPassword_WithInvalidEmailFormat_ReturnsBadRequest` | `400 Bad Request` | Fail (`DEF-001`) | **Pass** |
| IT-17 | `PasswordController` | `POST /api/password/reset` | `ResetPassword_WithValidToken_ReturnsOk_AndAllowsLoginWithNewPassword` | `200 OK`, new password logs in | Fail (`DEF-001`) | **Pass** |
| IT-18 | `PasswordController` | `POST /api/password/reset` | `ResetPassword_WithInvalidToken_ReturnsBadRequest` | `400 Bad Request` | Fail (`DEF-001`) | **Pass** |
| IT-19 | `PasswordController` | `POST /api/password/reset` | `ResetPassword_WithBlankToken_ReturnsBadRequest` | `400 Bad Request` | Fail (`DEF-001`) | **Pass** |
| IT-20 | `PasswordController` | `POST /api/password/reset` | `ResetPassword_WithUnknownEmail_ReturnsBadRequest` | `400 Bad Request` | Fail (`DEF-001`) | **Pass** |
| IT-21 | `ClassroomsController` | `POST /api/classroom` | `Create_WithValidDto_ReturnsCreated` | `201 Created` (`IsActive = true`) | **Pass** (`302.6 ms`) | N/A |
| IT-22 | `ClassroomsController` | `GET /api/classroom/{id}` | `GetById_ForExistingClassroom_ReturnsOk` | `200 OK` | **Pass** (`231.1 ms`) | N/A |
| IT-23 | `ClassroomsController` | `GET /api/classroom/{id}` | `GetById_ForNonExistingClassroom_ReturnsNotFound` | `404 Not Found` | **Pass** (`186.5 ms`) | N/A |
| IT-24 | `ClassroomsController` | `DELETE /api/classroom/{id}` | `Delete_ForExistingClassroom_ReturnsNoContent` | `204 No Content`, then `404` | **Pass** (`46,079 ms`*) | N/A |
| IT-25 | `CoursesController` | `POST /api/courses` | `Create_WithValidDto_ReturnsCreated` | `201 Created` | **Pass** (`135.1 ms`) | N/A |
| IT-26 | `CoursesController` | `GET /api/courses/{id}` | `GetById_ForExistingCourse_ReturnsOk` | `200 OK` | **Pass** (`177.5 ms`) | N/A |
| IT-27 | `CoursesController` | `GET /api/courses/{id}` | `GetById_ForNonExistingCourse_ReturnsNotFound` | `404 Not Found` | **Pass** (`96.2 ms`) | N/A |
| IT-28 | `CoursesController` | `PUT /api/courses/{id}` | `Update_ForExistingCourse_ReturnsNoContent` | `204 No Content` + persisted fields | **Pass** (`1,142.7 ms`) | N/A |

*\*First test executed in the unfiltered run; absorbed host boot, DB migrations, and seed initialization.*

---

## 9. Module Coverage Gap Matrix

| Layer / Module | Total in Repository | Automated Coverage | Ratio | Notable Untested Areas |
|---|---:|---:|---:|---|
| FluentValidation Validators | 12 | 12 | **100.0%** | None |
| Domain Subfolders | 15 | 9 | **60.0%** | `Admin`, `Certificates`, `Enrollments`, `Files`, `Identity` (covered via integration), `Notifications` |
| Backend API Controllers | 35 | 4 | **11.4%** | Admin (5), Assignments (2), Auth/Verification (1), Certificates (3), Community (4), Courses sub-controllers (6), Institutions (1), LiveSessions/Whiteboard (2), Notifications (1), Payments (2), Users (4) |
| Frontend Feature Modules (`EduLink.Frontend`) | 14 | 0 | **0.0%** | No Vitest, React Testing Library, or Playwright tests yet |
| Media Server (`EduLink.MediaServer`) | 3 routes + 5 socket modules | 0 | **0.0%** | `health`, `room`, `session` routes; `connection`, `room`, `producer`, `consumer`, `events` socket handlers |

---

## 10. Headless Browser Testing with Playwright (Recommendation & Plan)

### Should You Include Playwright?
- **Yes, if time permits:** Right now EduLink tests only the backend (Unit + Integration). Adding a focused **Playwright** E2E suite (6–7 flows in headless Chromium) completes the Testing Pyramid and lets you put real UI screenshots, trace logs, and end-to-end verification metrics in your report.
- **If your deadline is tight:** Do not stall writing—present the 361 verified backend test cases + coverage + `DEF-001`, add the manual acceptance table in Section 11, and list Playwright E2E tests under **Future Work**.

### Proposed Playwright E2E Test Plan (Mapped to Actual EduLink Routes)

| E2E ID | User Journey | Real `EduLink.Frontend` Routes | Key Assertions |
|---|---|---|---|
| E2E-01 | Authentication lifecycle | `/register` → `/login` → logout | User registers, JWT session persists across reload, invalid password displays error, logout clears session |
| E2E-02 | Role-based route protection | `/admin`, `/admin/audit-logs`, `/courses/create` | Unauthenticated user redirects to `/login`; Student role cannot access Admin views |
| E2E-03 | Course creation & catalog discovery | `/courses/create` → `/courses` → `/courses/:id` | Instructor creates course; course appears in catalog and detail page renders saved metadata |
| E2E-04 | Virtual classroom management | `/classrooms` → `/classrooms/join` → `/classrooms/:id` | Instructor creates classroom; student joins and views classroom dashboard |
| E2E-05 | Assignment & submission flow | `/classrooms/:classroomId/assignments/create` → `/assignments/:id` → `/submissions/:id` | Instructor publishes assignment; student submits; grade/feedback updates visibly |
| E2E-06 | Community Q&A interaction | `/community` → `/community/questions/:id` | User posts a question, navigates to detail page, submits an answer, and verifies persistence |
| E2E-07 | Responsive layout check | `/login`, `/courses`, `/home` | Zero horizontal overflow and key navigation visible at `1280×720` (desktop) and `390×844` (mobile) |

### What *Not* to Automate with Playwright
- **Multi-peer WebRTC audio/video (`LiveRoomPage`, `/classrooms/:classroomId/live`, `/live/:sessionId`):** Headless Chromium with fake media flags does not validate real audio/video codec negotiation, ICE/TURN traversal, or call quality through `mediasoup`. Document this under **Manual / Exploratory Acceptance Testing** and state this technical rationale explicitly in your report.

---

## 11. Manual / Exploratory Acceptance Test Table (Template)

`[What to write: Fill in actual test dates, browsers, tester names, pass/fail outcomes, and figure references to UI screenshots.]`

| ID | Feature | Steps / Scenario | Expected Outcome | Browser / Device | Status | Evidence |
|---|---|---|---|---|---|---|
| MT-01 | Live Video Session (WebRTC) | Instructor starts session on `/live/:sessionId`; 2 students join with mic/cam | Two-way audio/video streams connect via `EduLink.MediaServer` (`mediasoup`) with mute/unmute working | *[e.g., Chrome + Edge]* | *[Pending]* | *[Fig. X]* |
| MT-02 | Collaborative Whiteboard | Instructor and student draw simultaneously in live room | Strokes synchronize in real time via SignalR/WebSocket without noticeable lag | *[e.g., Chrome 131]* | *[Pending]* | *[Fig. X]* |
| MT-03 | Payment Checkout Flow | Student opens `/checkout/:courseId` and completes test payment | Redirects to `/payment/success/:courseId`; course unlocks in `/courses/:id/learn` | *[e.g., Chrome 131]* | *[Pending]* | *[Fig. X]* |
| MT-04 | Email Verification & Reset | Register new account, trigger `/forgot-password`, open `/verify-email` / `/reset-password` | Email links load valid pages and update account status | *[e.g., Firefox]* | *[Pending]* | *[Fig. X]* |
| MT-05 | Certificates & Verification | Complete course and open `/certificates` | Certificate renders and verification endpoint confirms authenticity | *[e.g., Chrome 131]* | *[Pending]* | *[Fig. X]* |
| MT-06 | Notifications | Trigger announcement/event; open `/notifications` | Real-time bell updates and notification appears in history | *[e.g., Chrome 131]* | *[Pending]* | *[Fig. X]* |
| MT-07 | Responsive Mobile UI | Navigate `/home`, `/courses`, `/classrooms` at `390×844` | Clean layout, readable typography, usable navigation menu | *[e.g., iOS Safari / Android Chrome]* | *[Pending]* | *[Fig. X]* |

---

## 12. Security, Build Advisories & Future Work

`[What to write: Reviewers value honest engineering reflection. Mention concrete, verifiable items from the codebase.]`

1. **Fix `DEF-001` (Integration collection collision):** Unify `[Collection("Auth")]` and `[Collection("Integration")]` so `dotnet test EduLink.IntegrationTest` runs cleanly **28 / 28** in a single command.
2. **Externalize test database credentials:** `EduLinkWebApplicationFactory.cs` currently hardcodes a local PostgreSQL connection string (`Password=admin`). Replace with environment variables, User Secrets, or **Testcontainers** for ephemeral, reproducible database isolation.
3. **Database reset between runs:** Add `Respawn` or per-test transaction rollback so repeated integration runs do not accumulate synthetic test rows in `eduLinkDb_Test`.
4. **Resolve NuGet security advisories (`NU1902` / `NU1903`):** Builds emitted **56 warnings** (`EduLink.UnitTest` graph) and **80 warnings** (`EduLink.IntegrationTest` graph) flagging known advisories in:
   - `AutoMapper 16.2.0` (high)
   - `Microsoft.Extensions.Identity.Core 10.0.8` (moderate/high)
   - `Microsoft.AspNetCore.Identity.EntityFrameworkCore 10.0.8` (moderate)
   - `Microsoft.AspNetCore.WebUtilities 2.3.0` (moderate)
   - `Microsoft.Bcl.Cryptography 10.0.2` (high)
   - `System.Security.Cryptography.Pkcs` (`10.0.0` / `10.0.10`, moderate/high)
   - `System.Security.Cryptography.Xml 10.0.10` (high)
5. **Expand API & Domain coverage:** Prioritize the 31 untested controllers (especially `Assignments`, `Payments`, `Enrollments`, `Community`, `Admin`, and `Certificates`) and add mocked service/use-case unit tests in `EduLink.Application`.
6. **Add Frontend & MediaServer test suites:** Implement Playwright E2E (Section 10), Vitest/React Testing Library component tests in `EduLink.Frontend`, and Jest/Supertest/Socket.IO signaling tests in `EduLink.MediaServer`.
7. **Automate via CI:** Add a GitHub Actions workflow running unit tests, integration tests (with a PostgreSQL service container), coverage upload, and `npm run build` / `npm run lint` on every pull request.

---

## 13. Appendix: Reproducible Commands

```powershell
# 1. Run Unit Tests with TRX report & Coverlet coverage (no database required)
dotnet test Backend/EduLink/tests/EduLink.UnitTest `
  --results-directory ./TestResults/unit `
  --logger "trx;LogFileName=unit-results.trx" `
  --collect:"XPlat Code Coverage"

# 2. Run Integration Tests (requires PostgreSQL on localhost:5432)
dotnet test Backend/EduLink/tests/EduLink.IntegrationTest `
  --results-directory ./TestResults/integration `
  --logger "trx;LogFileName=integration-results.trx" `
  --collect:"XPlat Code Coverage"

# 3. Workaround for DEF-001: run Auth collection in isolation
dotnet test Backend/EduLink/tests/EduLink.IntegrationTest `
  --no-build `
  --filter "FullyQualifiedName~EduLink.IntegrationTest.Auth" `
  --results-directory ./TestResults/integration-auth `
  --logger "trx;LogFileName=auth-results.trx" `
  --collect:"XPlat Code Coverage"

# 4. (Optional) Generate browsable HTML coverage charts for thesis screenshots
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator `
  -reports:"./TestResults/**/coverage.cobertura.xml" `
  -targetdir:"./TestResults/html-report" `
  -assemblyfilters:"+EduLink.*" `
  -classfilters:"-*.Migrations.*" `
  -reporttypes:Html
```
