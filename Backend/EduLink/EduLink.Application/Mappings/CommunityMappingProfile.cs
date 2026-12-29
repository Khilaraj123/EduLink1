using AutoMapper;
using EduLink.Application.DTOs.Community;
using EduLink.Domain.Community.Aggregates;

namespace EduLink.Application.Mappings;

public sealed class CommunityMappingProfile : Profile
{
    public CommunityMappingProfile()
    {
        CreateMap<Question, QuestionDto>()
            .ForMember(dest => dest.UpvoteCount, opt => opt.MapFrom(src => src.UpVoteCount))
            .ForMember(dest => dest.DownvoteCount, opt => opt.MapFrom(src => src.DownVoteCount))
            .ForMember(dest => dest.AnswerCount, opt => opt.MapFrom(src => src.Answers.Count))
            .ForMember(dest => dest.ScopeType, opt => opt.MapFrom(src => src.Scope));

        CreateMap<Answer, AnswerDto>()
            .ForMember(dest => dest.UpvoteCount, opt => opt.MapFrom(src => src.UpVoteCount))
            .ForMember(dest => dest.DownvoteCount, opt => opt.MapFrom(src => src.DownVoteCount))
            .ForMember(dest => dest.AuthorId, opt => opt.MapFrom(src => src.AuthorId))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));

        CreateMap<Comment, CommentDto>();
    }
}