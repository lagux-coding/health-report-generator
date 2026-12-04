using AutoMapper;
using CTMEDTECH.api.Domain.Entities;
using CTMEDTECH.api.Domain.Services;
using CTMEDTECH.api.Services.DTOs;

namespace CTMEDTECH.api.Services.Mapping;

/// <summary>
/// AutoMapper profile connecting domain processing results, EF entities, and API DTOs.
/// </summary>
public class LabMappingProfile : Profile
{
    public LabMappingProfile()
    {
        CreateMap<ProcessedMeasurement, LabMeasurement>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.LabRecordId, opt => opt.Ignore())
            .ForMember(dest => dest.LabRecord, opt => opt.Ignore());

        CreateMap<ProcessedIssue, LabRecordIssue>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.LabRecordId, opt => opt.Ignore())
            .ForMember(dest => dest.LabRecord, opt => opt.Ignore());

        CreateMap<ProcessedLabRecord, LabRecord>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.ImportBatchId, opt => opt.Ignore())
            .ForMember(dest => dest.ClientId, opt => opt.Ignore())
            .ForMember(dest => dest.IsDoctorApproved, opt => opt.Ignore())
            .ForMember(dest => dest.DoctorApprovedAtUtc, opt => opt.Ignore())
            .ForMember(dest => dest.ImportBatch, opt => opt.Ignore())
            .ForMember(dest => dest.Client, opt => opt.Ignore());

        CreateMap<DoctorFlag, DoctorFlagDto>();
    }
}
