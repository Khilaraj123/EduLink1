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
        private readonly List<SubmissionCriterionScore> _criterionScores = new();

        private Submission(
            Guid assignmentId,
            Guid studentId,
            SubmissionType contentType,
            string content,
            bool isLate,
            DateTime submittedAt,
            int attemptNumber = 1,
            bool isDraft = false)
        {
            AssignmentId = assignmentId;
            StudentId = studentId;
            ContentType = contentType;
            Content = content;
            this.isLate = isLate;
            SubmittedAt = submittedAt;
            AttemptNumber = attemptNumber;
            IsDraft = isDraft;
        }
        public Guid AssignmentId { get; private set; }
        public Guid StudentId { get; private set; }
        public SubmissionType ContentType { get; private set; }
        public string Content { get; private set; } = default!;
        public decimal? Score { get; private set; }
        public string? Feedback { get; private set; }
        public bool isLate {  get; private set; }
        public int AttemptNumber { get; private set; } = 1;
        public bool IsDraft { get; private set; }
        public DateTime SubmittedAt { get; private set; } = DateTime.UtcNow;
        public Assignment Assignment { get; private set; } = default!;
        public IReadOnlyCollection<FileAttachment> Attachments => _attachments.AsReadOnly();
        public IReadOnlyCollection<SubmissionCriterionScore> CriterionScores => _criterionScores.AsReadOnly();

        internal static Submission Create(
            Guid assignmentId,
            Guid studentId,
            SubmissionType contentType,
            string content,
            bool isLate,
            int attemptNumber = 1,
            bool isDraft = false)
        {
            return new Submission(
                assignmentId, 
                studentId, 
                contentType, 
                content, 
                isLate, 
                DateTime.UtcNow,
                attemptNumber,
                isDraft);
        }

        public void UpdateDraftContent(string content)
        {
            if (!IsDraft)
                throw new DomainException("Cannot edit content of a finalized submission.");
            Content = content;
            MarkUpdated();
        }

        public void FinalizeSubmission(bool isLate)
        {
            if (!IsDraft)
                throw new DomainException("Submission is already finalized.");
            IsDraft = false;
            this.isLate = isLate;
            SubmittedAt = DateTime.UtcNow;
            MarkUpdated();
        }

        public void GradeWithRubric(
            IReadOnlyCollection<RubricCriterion> criteria,
            IReadOnlyCollection<(Guid CriterionId, decimal Points, string? Comment)> scores,
            string? overallFeedback)
        {
            if (criteria.Count == 0)
                throw new DomainException("Assignment has no rubric criteria.");

            decimal total = 0;
            foreach (var entry in scores)
            {
                var criterion = criteria.FirstOrDefault(c => c.Id == entry.CriterionId)
                    ?? throw new DomainException($"Rubric criterion {entry.CriterionId} not found on this assignment.");

                if (entry.Points < 0 || entry.Points > criterion.MaxPoints)
                    throw new DomainException($"Score for '{criterion.Title}' must be between 0 and {criterion.MaxPoints}.");

                var existing = _criterionScores.FirstOrDefault(s => s.CriterionId == entry.CriterionId);
                if (existing is null)
                {
                    _criterionScores.Add(new SubmissionCriterionScore(Id, entry.CriterionId, entry.Points, entry.Comment));
                }
                else
                {
                    existing.Update(entry.Points, entry.Comment);
                }

                total += entry.Points;
            }

            Score = total;
            Feedback = overallFeedback;
            MarkUpdated();
        }

        public void Grade(Guid assignmentId, decimal score, string? feedback, decimal maxScore)
        {
            if (assignmentId != AssignmentId)
                throw new DomainException("Submission does not belong to the specified assignment.");
            if (score < 0 || score > maxScore)
                throw new DomainException($"Score must be between 0 and {maxScore}.");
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
