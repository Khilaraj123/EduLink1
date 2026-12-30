using EduLink.Domain.Common;

namespace EduLink.Domain.Learning.Aggregates
{
    public class Category : AuditableEntity
    {
        private Category() { }

        public Category(string name, string? description = null, Guid? createdBy = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Category name is required.");

            Name = name;
            Description = description;
            CreatedBy = createdBy;
        }

        public string Name { get; private set; } = default!;
        public string? Description { get; private set; }
        public bool IsActive { get; private set; } = true;

        public void UpdateDetails(string name, string? description = null, Guid? updatedBy = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Category name is required.");

            Name = name;
            Description = description;
            MarkUpdated(updatedBy);
        }

        public void Deactivate()
        {
            if (!IsActive)
                throw new DomainException("Category is already inactive.");

            IsActive = false;
        }

        public void Activate()
        {
            if (IsActive)
                throw new DomainException("Category is already active.");

            IsActive = true;
        }
    }
}
