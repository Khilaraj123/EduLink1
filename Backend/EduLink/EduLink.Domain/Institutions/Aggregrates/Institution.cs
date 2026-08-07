using EduLink.Domain.Common;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Domain.Institutions.Aggregrates
{
    public class Institution : SoftDeleteEntity
    {
        private Institution() { }

        public Institution(
        string name,
        string domain,
        Guid adminUserId,
        InstitutionPlan plan,
        string? logoUrl = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Institution name is required.");

            if (string.IsNullOrWhiteSpace(domain))
                throw new DomainException("Institution domain is required.");

            if (adminUserId == Guid.Empty)
                throw new DomainException("Admin user is required.");

            Name = name;
            Domain = domain.ToLowerInvariant();
            AdminUserId = adminUserId;
            Plan = plan;
            LogoUrl = logoUrl;
        }

        public string Name { get; private set; } = default!;
        public string Domain { get; private set; } = default!;
        public string? LogoUrl { get; private set; }
        public Guid AdminUserId { get; private set; }
        public InstitutionPlan Plan { get; private set; } = default!;

        public void UpdateDetails(string name, string? logoUrl)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Institution name is required.");

            Name = name;
            LogoUrl = logoUrl;
        }

        public void UpdateDomain(string domain)
        {
            if (string.IsNullOrWhiteSpace(domain))
                throw new DomainException("Institution domain is required.");

            Domain = domain.ToLowerInvariant();
        }

        public void ChangePlan(InstitutionPlan plan)
        {
            if (Plan == plan)
                throw new DomainException($"Institution is already on the {plan} plan.");

            Plan = plan;
        }

        public void TransferAdmin(Guid newAdminUserId)
        {
            if (newAdminUserId == Guid.Empty)
                throw new DomainException("New admin user is required.");

            if (newAdminUserId == AdminUserId)
                throw new DomainException("User is already the admin of this institution.");

            AdminUserId = newAdminUserId;
        }
    }
}
