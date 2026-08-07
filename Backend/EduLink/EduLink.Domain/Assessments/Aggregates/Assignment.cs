using EduLink.Domain.Assessments.Events;
using EduLink.Domain.Common;
using EduLink.Domain.Files.Aggregates;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Domain.Assessments.Aggregates
{
    public class Assignment : AuditableEntity
    {
        private readonly List<Submission> _submissions = new();
        private readonly List<FileAttachment> _attachments = new();

        private Assignment() { }
        public Guid ClassroomId { get; private set; }
        public string Title { get; private set; } = default!;
        public string Description { get; private set; } = default!;
        public DateTime DueDate { get; private set; }
        public Decimal MaxScore { get; private set; } = 100;
        public bool AllowLate { get; private set; }
        public IReadOnlyCollection<Submission> Submissions =>
        _submissions.AsReadOnly();
        public IReadOnlyCollection<FileAttachment> Attachments =>
            _attachments.AsReadOnly();

        public Assignment(
            Guid classroomId,
            string title,
            string description,
            DateTime dueDate,
            decimal maxScore,
            bool allowLate = false)
        {
            ClassroomId = classroomId;
            Title = title;
            Description = description;
            DueDate = dueDate;
            MaxScore = maxScore;
            AllowLate = allowLate;
        }

        public void UpdateDetails(string title, 
            string description, 
            DateTime dueDate, 
            decimal maxScore, 
            bool allowLate)
        {
            Title = title;
            Description = description;
            DueDate = dueDate;
            MaxScore = maxScore;
            AllowLate = allowLate;
            MarkUpdated();
        }

        public Submission Submit(
            Guid studentId,
            SubmissionType type,
            string content)
        {
            if (_submissions.Any(x => x.StudentId == studentId))
                throw new DomainException("Student has already submitted this assignment.");

            bool isLate = DateTime.UtcNow > DueDate;

            if(isLate && !AllowLate)
                throw new DomainException("Late submissions are not allowed for this assignment.");

            var submission = Submission.Create(Id, studentId, type, content, isLate);

            _submissions.Add(submission);

            AddDomainEvent(
            new AssignmentSubmittedEvent(submission));

            return submission;
        }

        public void GradeSubmission(
            Guid submissionId,
            Guid gradedById,
            decimal score,
            string? feedback)
        {
            var submission = Submissions.FirstOrDefault(s => s.Id == submissionId)
                ?? throw new DomainException("Submission not found.");

            submission.Grade(gradedById, score, feedback, MaxScore);
        }

        public void AddAttachment(FileAttachment attachment)
        {
            if (attachment == null)
                throw new ArgumentNullException(nameof(attachment));

            _attachments.Add(attachment);
        }

        public Submission? GetSubmissionByStudent(Guid studentId)
        {
            return _submissions.FirstOrDefault(s => s.StudentId == studentId);
        }
    }
}
