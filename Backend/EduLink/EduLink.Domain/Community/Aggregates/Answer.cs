using EduLink.Domain.Common;
using EduLink.Domain.Identity.Aggregates;

namespace EduLink.Domain.Community.Aggregates
{
    public class Answer : SoftDeleteEntity
    {
        private Answer() { }

        internal Answer(
            Guid questionId,
            Guid authorId,
            string body)
        {
            if (questionId == Guid.Empty)
                throw new DomainException("Question is required.");

            if (authorId == Guid.Empty)
                throw new DomainException("Author is required");

            if (string.IsNullOrWhiteSpace(body))
                throw new DomainException("Answer Body is required");

            QuestionId = questionId;
            AuthorId = authorId;
            Body = body;
        }

        public Guid QuestionId { get; private set; }
        public Guid AuthorId { get; private set; }
        public string Body { get; private set; } = default!;
        public int UpVoteCount { get; private set; }
        public int DownVoteCount { get; private set; }
        public bool IsAccepted { get; private set; }

        public void UpdateBody(string body)
        {
            if (string.IsNullOrWhiteSpace(body))
                throw new DomainException("Answer Body is required");

            Body = body;
        }

        public void UpVote()
        {
            UpVoteCount++;
        }

        public void DownVote()
        {
            DownVoteCount++;
        }

        public void RemoveUpVote()
        {
            if (UpVoteCount > 0)
                UpVoteCount--;
        }

        public void RemoveDownVote()
        {
            if (DownVoteCount > 0)
                DownVoteCount--;
        }

        public void Accept(Question question)
        {
            if (question.Id != QuestionId)
                throw new DomainException("Answer does not belong to this question.");

            if (IsAccepted)
                throw new DomainException("Answer is already accepted.");

            if (question.Answers.Any(a => a.IsAccepted))
                throw new DomainException("Question already has an accepted answer.");

            IsAccepted = true;
            question.MarkAsAnswered();
        }
    }
}
