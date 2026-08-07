# 🎓 EduLink — Integrated EdTech Platform

[![Framework](https://img.shields.io/badge/.NET-10.0-blue.svg)](https://dotnet.microsoft.com/)
[![Frontend](https://img.shields.io/badge/React-19.0-blue.svg)](https://react.dev/)
[![Build Tool](https://img.shields.io/badge/Vite-8.0-blue.svg)](https://vite.dev/)
[![Database](https://img.shields.io/badge/PostgreSQL-16.0-blue.svg)](https://www.postgresql.org/)

**EduLink** is a next-generation, full-stack educational technology platform that merges the best elements of **Google Classroom** (virtual classrooms and assignment management), **Coursera** (a marketplace for paid and free courses), and **LinkedIn Learning** (professional networking, skill endorsements, badges, and career development). The platform is designed to serve students, instructors, educational institutions, and corporate clients in a single unified ecosystem.

---

## 📌 Table of Contents
1. [Core Pillars](#-core-pillars)
2. [Stakeholders & User Roles](#-stakeholders--user-roles)
3. [Technology Stack](#-technology-stack)
4. [System Architecture](#-system-architecture)
5. [Database Design](#-database-design)
6. [Core Data Flows](#-core-data-flows)
7. [Directory Structure](#-directory-structure)
8. [Setup & Running Guide](#-setup--running-guide)
9. [Default Seeded Credentials](#-default-seeded-credentials)

---

## 🌟 Core Pillars

| Pillar | Description | Conceptual Inspiration |
| :--- | :--- | :--- |
| **Learning Marketplace** | Instructors publish paid or free courses; students enroll, complete courses, and earn verifiable certificates. | *Coursera / Udemy* |
| **Virtual Classroom** | Live and asynchronous learning spaces containing assignments, rubrics, announcements, and grading. | *Google Classroom* |
| **Knowledge Community** | Tag-based Q&A discussion boards featuring upvoting, downvoting, expert tagging, and community moderation. | *Quora / Stack Overflow* |
| **Professional Network** | Rich profiles showing portfolios, skill endorsements, and credentials, promoting career development. | *LinkedIn Learning* |
| **Live Collaboration** | Classroom-level scheduling of live video sessions featuring virtual whiteboards, chat, and attendee tracking. | *Zoom / Miro* |

---

## 👥 Stakeholders & User Roles

- **Guest / Visitor:** Unauthenticated user who can browse public courses, view curriculum previews, and read the Q&A boards.
- **Student / Learner:** Enrolled user who can buy or enroll in courses, join classrooms via invitation links/codes, submit assignments, ask/answer questions, and earn certificates/badges.
- **Instructor / Teacher:** Content creator who can build courses, publish lessons, host live sessions, create classrooms, and grade submissions.
- **Institution Admin:** Enterprise user who manages members, bulk-enrolls users in classrooms, and views organization-wide learning metrics.
- **Platform Admin:** Superuser responsible for platform configuration, user roles management, course publishing approvals, and system metrics audits.
- **Moderator:** Community manager tasked with reviewing reports on Q&A posts and resolving content policy violations.

---

## 🛠️ Technology Stack

### Backend
- **Core Framework:** `.NET 10.0` (C# ASP.NET Core Web API)
- **Database ORM:** Entity Framework Core (EF Core) with `Npgsql` (PostgreSQL)
- **Real-Time Communication:** ASP.NET Core `SignalR` (WebSockets)
- **Logging & Monitoring:** `Serilog` (Console & File rollouts)
- **PDF Generation:** `QuestPDF` (Community License)
- **API Versioning:** `Asp.Versioning.Mvc` (v1.0 default versioning via URL path `/api/v1/...`)
- **API Documentation:** Swashbuckle OpenAPI 3.0 / Swagger UI
- **Rate Limiting:** `AspNetCoreRateLimit` (IP and authenticated client rate limits)

### Frontend
- **Core Library:** `React 19` (TypeScript)
- **Build Tool:** `Vite 8`
- **Routing:** `React Router v7`
- **State Management:** `Zustand` (Client State) + `@tanstack/react-query` (Server Cache & Synchronization)
- **Styling:** `Tailwind CSS v4` + Headless UI components (`shadcn/ui`)
- **Rich Text Editor:** `TipTap` (For Q&A markdown inputs and grading review templates)
- **Video Stream Player:** `Video.js` (For lesson video streaming with progress tracking)
- **Forms & Validation:** `React Hook Form` & `Zod` schema validation
- **Real-Time Websocket Client:** `@microsoft/signalr` JS library
- **Animations:** `Framer Motion`

---

## 🏗️ System Architecture

The EduLink backend follows the **Clean Architecture (Onion Architecture)** pattern to separate core business rules from external frameworks, infrastructure, and delivery layers.

```mermaid
graph TD
    %% Define Clean Architecture layers
    subgraph Presentation ["Presentation Layer (EduLink.API)"]
        Controllers[API Controllers]
        Middlewares[Middlewares & Filters]
        Swagger[Swagger & Versioning]
    end

    subgraph Application ["Application Layer (EduLink.Application)"]
        UseCases[Use Cases / CQRS MediatR]
        DTOs[DTOs & Mappings]
        Validators[FluentValidators]
        AppInterfaces[Interfaces]
    end

    subgraph Domain ["Domain Layer (EduLink.Domain)"]
        Entities[Core Entities & Aggregates]
        ValueObjects[Value Objects]
        DomainEvents[Domain Events]
        RepoInterfaces[Repository Interfaces]
    end

    subgraph Infrastructure ["Infrastructure Layer (EduLink.Infrastructure)"]
        AuthService[JWT & Security Services]
        BackgroundJobs[Hosted Background Services]
        SignalRHubs[SignalR Hubs]
        PaymentMocks[Mock Payment Adapters]
    end

    subgraph Persistence ["Persistence Layer (EduLink.Persistence)"]
        DbContext[EF Core ApplicationDbContext]
        PostgreSQLRepositories[PostgreSQL Repositories]
        DataSeeding[Database Data Seeding]
    end

    %% Define dependencies between layers (Clean Architecture rule: pointing inward)
    Presentation --> Application
    Presentation --> Infrastructure
    Presentation --> Persistence

    Infrastructure --> Application
    Persistence --> Application

    Application --> Domain
    Infrastructure --> Domain
    Persistence --> Domain
```

### Clean Architecture Components:
1. **Domain Layer (`EduLink.Domain`):** Contains pure business models, value objects, domain-specific events, and core Repository interfaces. Free of external dependencies.
2. **Application Layer (`EduLink.Application`):** Coordinates application workflows. Uses **CQRS (Command Query Responsibility Segregation)** pattern implemented via `MediatR`. Handles DTO mappings (AutoMapper) and request payload validations (FluentValidation).
3. **Infrastructure Layer (`EduLink.Infrastructure`):** Implements system interfaces such as PDF Certificate generation, JWT token lifecycle management, SignalR real-time hubs, and mock integrations for Payment Gateways (Stripe, Esewa, Khalti). Hosts three crucial `IHostedService` background jobs:
   - **`EmailQueueJob`**: Transactional email dispatcher queue.
   - **`VideoProcessingJob`**: Simulated video HLS transcoder worker.
   - **`CertificateGeneratorJob`**: Generates and seals PDF certificates on demand.
4. **Persistence Layer (`EduLink.Persistence`):** Integrates EF Core configured for PostgreSQL. Manages physical repositories, Entity mappings, DB Migrations, and seeds default database instances.
5. **Presentation Layer (`EduLink.API`):** The RESTful entry point, configuring ASP.NET Core middleware pipelines (RateLimiting, ExceptionHandling, SecurityHeaders), API versioning controllers, and OpenApi endpoint specifications.

---

## 🗄️ Database Design

EduLink relies on PostgreSQL for robust, schema-driven storage, featuring logical schemas and optimized indexing.

### Schema Principles:
- **UUID v4 Keys:** Consistent usage of UUIDs across primary keys.
- **Timezones:** Timezone-aware timestamp storage using `TIMESTAMPTZ`.
- **Soft Deletes:** Safety coverage through `IsDeleted` and `DeletedAt` parameters on deletion-prone tables.
- **Search Vectors:** PostgreSQL `TSVECTOR` columns indexed via `GIN` for full-text course searches and Q&A search queries.
- **Row-Level Security (RLS):** Enabled on sensitive tenant schemas.

```mermaid
erDiagram
    USER {
        Guid id PK
        string email
        string password_hash
        string full_name
        string role
        bool is_verified
        bool is_active
        DateTime created_at
    }
    USER_PROFILE {
        Guid user_id PK, FK
        string headline
        string location
        string website_url
        string skills_list
    }
    COURSE {
        Guid id PK
        Guid instructor_id FK
        Guid category_id FK
        string title
        string slug
        decimal price
        string level
        string status
    }
    LESSON {
        Guid id PK
        Guid section_id FK
        string title
        string type
        string video_url
        int duration_seconds
        bool is_free
    }
    ENROLLMENT {
        Guid id PK
        Guid student_id FK
        Guid course_id FK
        int progress_percent
        DateTime enrolled_at
    }
    CLASSROOM {
        Guid id PK
        Guid instructor_id FK
        Guid course_id FK
        string name
        string invite_code
        bool is_active
    }
    ASSIGNMENT {
        Guid id PK
        Guid classroom_id FK
        string title
        DateTime due_date
        decimal max_score
    }
    SUBMISSION {
        Guid id PK
        Guid assignment_id FK
        Guid student_id FK
        string content_url
        decimal score
        string feedback
        bool is_late
    }
    CERTIFICATE {
        Guid id PK
        Guid user_id FK
        Guid course_id FK
        string verification_code
        DateTime issued_at
    }

    USER ||--|| USER_PROFILE : "has"
    USER ||--o{ COURSE : "teaches"
    USER ||--o{ ENROLLMENT : "has"
    USER ||--o{ SUBMISSION : "submits"
    COURSE ||--o{ LESSON : "contains"
    COURSE ||--o{ ENROLLMENT : "receives"
    USER ||--o{ CLASSROOM : "manages"
    CLASSROOM ||--o{ ASSIGNMENT : "hosts"
    ASSIGNMENT ||--o{ SUBMISSION : "contains"
    USER ||--o{ CERTIFICATE : "earns"
```

---

## 🔄 Core Data Flows

### 1. Assignment Submission Flow
```mermaid
sequenceDiagram
    autonumber
    actor Student
    participant UI as React Frontend
    participant S3 as AWS S3 Storage
    participant API as ASP.NET Core API
    participant DB as PostgreSQL DB
    participant MediatR as MediatR Event Bus
    participant Hub as SignalR Notification Hub
    actor Instructor

    Student->>UI: Selects assignment & uploads file
    UI->>API: Requests pre-signed upload URL
    API-->>UI: Returns S3 pre-signed URL
    UI->>S3: Uploads file attachment directly
    S3-->>UI: Upload completion confirmation
    UI->>API: POST /api/v1/assignments/{id}/submissions
    API->>API: Validates membership, attempt limits & deadlines
    API->>DB: Persists Submission (computes is_late automatically)
    API->>MediatR: Publishes SubmissionCreatedEvent
    MediatR->>Hub: Triggers SignalR notification
    Hub-->>Instructor: Delivers real-time notification of submission
    MediatR->>API: Queues email via EmailQueueJob
    API-->>UI: Returns 201 Created (Submission Successful)
```

### 2. Payment & Enrollment Flow
```mermaid
sequenceDiagram
    autonumber
    actor Student
    participant UI as React Frontend
    participant Stripe as Stripe Gateway
    participant API as ASP.NET Core API
    participant DB as PostgreSQL DB
    participant MediatR as MediatR Event Bus
    participant Job as Certificate Queue

    Student->>UI: Clicks "Enroll" on paid course
    UI->>API: POST /api/v1/payments/checkout
    API->>Stripe: Generates PaymentIntent
    Stripe-->>API: Returns client_secret
    API-->>UI: Transmits client_secret to client
    UI->>Stripe: Displays Payment Element & processes card
    Stripe-->>UI: Processes transaction (succeeded)
    Stripe->>API: Dispatches payment_intent.succeeded webhook
    API->>API: Verifies webhook cryptographic signature
    API->>DB: Atomically creates Payment & Enrollment records
    API->>MediatR: Publishes CourseEnrolledEvent
    MediatR->>Job: Registers progress triggers
    API-->>UI: Course unlocked & student redirected to player
```

---

## 📂 Directory Structure

```text
EduLink/
│
├── Backend/                         # ASP.NET Core Clean Architecture Solutions
│   └── EduLink/
│       ├── EduLink.API/             # Presentation Layer: Controllers, Middlewares, Extensions
│       ├── EduLink.Application/     # Application Layer: MediatR Commands, Queries, DTOs, Mappings
│       ├── EduLink.Domain/          # Domain Layer: Core Entities, Value Objects, Domain Events
│       ├── EduLink.Infrastructure/  # Infrastructure Layer: SignalR, PDF, Background Jobs, Gateways
│       ├── EduLink.Persistence/     # Persistence Layer: DbContext, PostgreSQL Repositories, Migrations, Seeds
│       ├── EduLink.slnx             # Visual Studio Solution Metadata file
│       └── Logs/                    # Backend application rolling logs
│
├── Frontend/                        # React Frontend Application
│   └── EduLink/
│       ├── public/                  # Public assets
│       ├── src/                     # Application source code
│       │   ├── components/          # Reusable shared UI elements
│       │   ├── features/            # Feature-sliced modules (auth, courses, classroom, community, live)
│       │   ├── lib/                 # Axios clients and library configurations
│       │   ├── main.tsx             # Application mount point
│       │   └── index.css            # Tailwind global layout imports
│       ├── package.json             # NPM dependencies & scripts
│       ├── tsconfig.json            # TypeScript configuration
│       └── vite.config.ts           # Vite server settings
│
├── SAD & Resources/                 # System Analysis & Design Documents and assets
│   ├── EduLink_SAD.pdf              # Comprehensive SAD document
│   ├── ClassDiagram1.png            # Visual Database/Domain class mappings
│   └── EduLink SAD Presentation.pdf # Presentation slide notes
│
└── ReadMe.md                        # Project main documentation (This file)
```

---

## 🚀 Setup & Running Guide

### 🛠️ Prerequisites
1. **.NET SDK 10.0** installed on your machine.
2. **Node.js** (v18.0 or newer) and **npm** installed.
3. **PostgreSQL Server** (v14+) running locally or accessible online.

---

### 💻 1. Running the Backend API

1. Navigate to the backend directory:
   ```bash
   cd Backend/EduLink
   ```

2. Open `EduLink.API/appsettings.json` and configure your **PostgreSQL Connection String**:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Port=5432;Database=eduLinkDb;Username=postgres;Password=YOUR_PASSWORD"
   }
   ```
   > [!TIP]
   > Adjust SMTP settings under `EmailSettings` if you want emails to deliver correctly through a local account.

3. Restore dependencies:
   ```bash
   dotnet restore
   ```

4. Build and Run the project:
   ```bash
   dotnet run --project EduLink.API/EduLink.API.csproj
   ```
   > [!NOTE]
   > The API will boot on `http://localhost:5000` (or `https://localhost:5001`). 
   > On startup, **Entity Framework Core automatically runs database migrations** to create all tables and seeds the roles and default administrator account.

5. You can view the OpenAPI interactive documentation by navigating to the Swagger UI:
   ```url
   http://localhost:5000/swagger
   ```

---

### 🎨 2. Running the React Frontend

1. Navigate to the frontend directory:
   ```bash
   cd Frontend/EduLink
   ```

2. Install the necessary package dependencies:
   ```bash
   npm install
   ```

3. Ensure the API endpoint in `src/lib/axios.ts` points to the correct backend host (defaults to `http://localhost:5000/api`).

4. Boot up the Vite local development server:
   ```bash
   npm run dev
   ```

5. Open your browser and navigate to the link output by Vite (usually `http://localhost:5173`).

---

## 🔑 Default Seeded Credentials

Upon the initial execution of the database migration, a default administrator is seeded so you can log in right away and access all features:

- **Username / Email:** `admin@edulink.com`
- **Password:** `Admin@12345!`
- **Assigned Role:** `Admin`

> [!WARNING]
> Please change this default password in a production environment or when deploying the platform to a live staging environment.
