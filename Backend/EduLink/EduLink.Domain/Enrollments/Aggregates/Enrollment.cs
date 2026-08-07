using EduLink.Domain.Common;
using EduLink.Domain.Enrollments.Events;
using EduLink.Domain.Identity.Aggregates;
using EduLink.Domain.Learning.Aggregates;


namespace EduLink.Domain.Enrollments.Aggregates
{
    public class Enrollment : AuditableEntity
    {
        private Enrollment() { }

        public Enrollment(Guid studentId, Guid courseId, Guid? paymentId)
        {
            if (studentId == Guid.Empty)
                throw new DomainException("StudentId");

            if (courseId == Guid.Empty)
                throw new DomainException("Course is required");

            StudentId = studentId;
            CourseId = courseId;
            PaymentId = paymentId;
            EnrolledAt = DateTime.UtcNow;
            ProgressPercent = 0;

            AddDomainEvent(new StudentEnrolledEvent(Id, studentId, courseId));
        }

        public Guid StudentId { get; private set; }
        public Guid CourseId { get; private set; }
        public Guid? PaymentId { get; private set; }
        public DateTime EnrolledAt { get; private set; }
        public DateTime? CompletedAt { get; private set; }
        public decimal ProgressPercent { get; private set; }
        public bool IsCompleted => CompletedAt.HasValue;

        public void UpdateProgress(decimal percent)
        {
            if (IsCompleted)
                throw new DomainException("Cannot update progress on a completed enrollment.");

            if (percent < 0 || percent > 100)
                throw new DomainException("Progress must be between 0 and 100.");

            if (percent < ProgressPercent)
                throw new DomainException("Progress cannot go backwards.");

            ProgressPercent = percent;

            AddDomainEvent(new ProgressUpdatedEvent(Id, StudentId, CourseId, ProgressPercent));

            if (ProgressPercent == 100)
                Complete();
        }

        private void Complete()
        {
            if(IsCompleted)
                throw new DomainException("Enrollment is already completed.");

            CompletedAt = DateTime.UtcNow;
            ProgressPercent = 100;

            AddDomainEvent(new CourseCompletedEvent(Id, StudentId, CourseId));
        }
    }
}
