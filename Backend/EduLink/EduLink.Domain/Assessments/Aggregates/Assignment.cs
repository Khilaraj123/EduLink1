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
        private readonly List<RubricCriterion> _rubricCriteria = new();

        private Assignment() { }
        public Guid ClassroomId { get; private set; }
        public string Title { get; private set; } = default!;
        public string Description { get; private set; } = default!;
        public DateTime DueDate { get; private set; }
        public Decimal MaxScore { get; private set; } = 100;
        public bool AllowLate { get; private set; }
        public bool AllowResubmission { get; private set; }
        public int MaxAttempts { get; private set; } = 1;
        public IReadOnlyCollection<Submission> Submissions =>
            _submissions.AsReadOnly();
        public IReadOnlyCollection<FileAttachment> Attachments =>
            _attachments.AsReadOnly();
        public IReadOnlyCollection<RubricCriterion> RubricCriteria =>
            _rubricCriteria.AsReadOnly();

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

        public void ConfigureResubmission(bool allowResubmission, int maxAttempts)
        {
            if (maxAttempts < 1)
                throw new DomainException("Max attempts must be at least 1.");

            if (!allowResubmission && maxAttempts > 1)
                throw new DomainException("Max attempts must be 1 when resubmissions are disabled.");

            AllowResubmission = allowResubmission;
            MaxAttempts = maxAttempts;
            MarkUpdated();
        }

        public RubricCriterion AddRubricCriterion(string title, string? description, decimal maxPoints, int orderIndex)
        {
            var criterion = new RubricCriterion(Id, title, description, maxPoints, orderIndex);
            _rubricCriteria.Add(criterion);
            MarkUpdated();
            return criterion;
        }

        public void RemoveRubricCriterion(Guid criterionId)
        {
            var criterion = _rubricCriteria.FirstOrDefault(c => c.Id == criterionId)
                ?? throw new DomainException("Rubric criterion not found.");
            _rubricCriteria.Remove(criterion);
            MarkUpdated();
        }

        public Submission Submit(
            Guid studentId,
            SubmissionType type,
            string content,
            bool isDraft = false)
        {
            var studentSubmissions = _submissions.Where(x => x.StudentId == studentId && !x.IsDraft).ToList();

            if (!isDraft && studentSubmissions.Count > 0 && !AllowResubmission)
                throw new DomainException("Student has already submitted this assignment.");

            if (!isDraft && studentSubmissions.Count >= MaxAttempts)
                throw new DomainException($"Maximum submission attempts ({MaxAttempts}) reached.");

            bool isLate = !isDraft && DateTime.UtcNow > DueDate;

            if (isLate && !AllowLate)
                throw new DomainException("Late submissions are not allowed for this assignment.");

            var attemptNumber = studentSubmissions.Count + 1;
            var submission = Submission.Create(Id, studentId, type, content, isLate, attemptNumber, isDraft);

            _submissions.Add(submission);

            if (!isDraft)
            {
                AddDomainEvent(new AssignmentSubmittedEvent(submission));
            }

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

            submission.Grade(Id, score, feedback, MaxScore);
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
