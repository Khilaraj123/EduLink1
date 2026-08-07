using EduLink.Domain.Institutions.Aggregrates;

namespace EduLink.Application.Interfaces.Persistence.Repositories
{
    public interface IInstitutionRepository : IBaseRepository<Institution>
    {
        Task<IReadOnlyCollection<Institution>> GetByDomainAsync(string Domain,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<Institution>> GetByAdminUserAsync(Guid adminUserId,
            CancellationToken cancellationToken = default);
    }
}
