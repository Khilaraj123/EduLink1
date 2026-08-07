using AutoMapper;
using EduLink.Application.DTOs.Certificate;
using EduLink.Domain.Certificates.Aggregates;

namespace EduLink.Application.Mappings;

public sealed class CertificateMappingProfile : Profile
{
    public CertificateMappingProfile()
    {
        // Aggregate -> DTO only
        CreateMap<Certificate, CertificateDto>();
    }
}