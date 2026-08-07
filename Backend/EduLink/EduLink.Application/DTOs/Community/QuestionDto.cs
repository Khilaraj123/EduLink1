using System;
using System.Collections.Generic;
using System.Text;

namespace EduLink.Application.DTOs.Community
{
    public sealed record QuestionDto
    {
        public Guid Id { get; init; }
        public Guid AuthorId { get; init; }
        public string Title { get; init; } = string.Empty;
        public string Body { get; init; } = string.Empty;
        public IReadOnlyCollection<string> Tags { get; init; } = [];
        public int UpvoteCount { get; init; }
        public int DownvoteCount { get; init; }
        public int AnswerCount { get; init; }
        public bool IsAnswered { get; init; }
        public string ScopeType { get; init; } = string.Empty;
        public Guid? ScopeId { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
