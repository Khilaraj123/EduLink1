using EduLink.Domain.Common;
using EduLink.Domain.Files.Aggregates;

namespace EduLink.Domain.Community.Aggregates
{
    public class Question : SoftDeleteEntity
    {
        private readonly List<string> _tags = new();
        private readonly List<Answer> _answers = new();
        private readonly List<Guid> _attachmentIds = new();

        private Question() { }

        public Question (
            Guid authorId,
            string title,
            string body,
            string scope = "Global",
            Guid? scopeId = null)
        {
            if (authorId == Guid.Empty)
                throw new DomainException("Author is required");

            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("Question Title is required");

            if (string.IsNullOrWhiteSpace(body))
                throw new DomainException("Question Body is required");

            if (string.IsNullOrWhiteSpace(scope))
                throw new DomainException("Scope is required.");

            AuthorId = authorId;
            Title = title;
            Body = body;
            Scope = scope;
            ScopeId = scopeId;
        }
        public Guid AuthorId { get; private set; }
        public string Title { get; private set; } = default!;
        public string Body { get; private set; } = default!;
        public string Scope { get; private set; } = "Global";
        public Guid? ScopeId { get; private set; }
        public int UpVoteCount {  get; private set; }
        public int DownVoteCount { get; private set; }
        public bool IsAnswered { get; private set; }

        public IReadOnlyCollection<string> Tags => _tags.AsReadOnly();
        public IReadOnlyCollection<Guid> AttachmentIds
            => _attachmentIds.AsReadOnly();
        public IReadOnlyCollection<Answer> Answers => _answers.AsReadOnly();

        public void UpdateContent(string title, string body)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("Question title is required.");

            if (string.IsNullOrWhiteSpace(body))
                throw new DomainException("Question body is required.");

            Title = title;
            Body = body;
        }

        public void AddTag(string tag)
        {
            if (string.IsNullOrWhiteSpace(tag))
                throw new DomainException("Tag cannot be empty.");

            if (_tags.Contains(tag, StringComparer.OrdinalIgnoreCase))
                throw new DomainException($"Tag '{tag}' already exists.");

            _tags.Add(tag);
        }

        public void RemoveTag(string tag)
        {
            var existing = _tags.FirstOrDefault(t =>
                t.Equals(tag, StringComparison.OrdinalIgnoreCase));

            if (existing is null)
                throw new DomainException($"Tag '{tag}' not found.");

            _tags.Remove(existing);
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

        public void AddAttachment(Guid attachmentId)
        {
            if (attachmentId == Guid.Empty)
                throw new DomainException("Attachment is required.");

            if (_attachmentIds.Contains(attachmentId))
                return;

            _attachmentIds.Add(attachmentId);
        }

        public Answer PostAnswer(Guid authorId, string body)
        {
            if (IsDeleted)
                throw new DomainException("Cannot answer a deleted question.");

            var answer = new Answer(Id, authorId, body);
            _answers.Add(answer);
            return answer;
        }

        internal void MarkAsAnswered()
        {
            IsAnswered = true;
        }
    }
}
