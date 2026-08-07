using EduLink.Domain.Common;
using EduLink.Domain.Files.Aggregates;
using EduLink.Domain.Identity.Aggregates;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Domain.Assessments.Aggregates
{
    public class Submission : AuditableEntity
    {
        private Submission() { }

        private readonly List<FileAttachment> _attachments = new();

        private Submission(
            Guid assignmentId,
            Guid studentId,
            SubmissionType contentType,
            string content,
            bool isLate,
            DateTime submittedAt)
        {
            AssignmentId = assignmentId;
            StudentId = studentId;
            ContentType = contentType;
            Content = content;
            this.isLate = isLate;
            SubmittedAt = DateTime.UtcNow;
        }
        public Guid AssignmentId { get; private set; }
        public Guid StudentId { get; private set; }
        public SubmissionType ContentType { get; private set; }
        public string Content { get; private set; } = default!;
        public decimal? Score { get; private set; }
        public string? Feedback { get; private set; }
        public bool isLate {  get; private set; }
        public DateTime SubmittedAt { get; private set; } = DateTime.UtcNow;
        public Assignment Assignment { get; private set; } = default!;
        public IReadOnlyCollection<FileAttachment> Attachments => _attachments.AsReadOnly();

        internal static Submission Create(
            Guid assignmentId,
            Guid studentId,
            SubmissionType contentType,
            string content,
            bool isLate)
        {
            return new Submission(
                assignmentId, 
                studentId, 
                contentType, 
                content, 
                isLate, 
                DateTime.UtcNow);
        }

        public void Grade(Guid assignmentId,decimal score, string? feedback, decimal maxScore)
        {
            if (score < 0 || score > maxScore)
                throw new DomainException($"Score must be between 0 and {maxScore}.");
            AssignmentId = assignmentId;
            Score = score;
            Feedback = feedback;
            MarkUpdated();
        }

        public void AddAttachment(FileAttachment attachment)
        {
            if (attachment == null)
                throw new ArgumentNullException(nameof(attachment));
            _attachments.Add(attachment);
            MarkUpdated();
        }
    }
}
