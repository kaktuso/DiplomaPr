using AutoMapper;
using Diploma1.Application.DTO;
using Diploma1.Domain.Entities;
using System;

namespace Diploma1.Application.Mappings
{
    public class CommonProfile : Profile
    {
        public CommonProfile()
        {
            CreateMap<Department, DepartmentDto>().ReverseMap();
            CreateMap<Workplace, WorkplaceDto>().ReverseMap();
            CreateMap<Attestation, AttestationDto>().ReverseMap();
            CreateMap<MonitoringRecord, MonitoringRecordDto>().ReverseMap();
            CreateMap<RegulatoryDocument, RegulatoryDocumentDto>()
                .ReverseMap()
                .ForMember(d => d.Content, o => o.MapFrom(_ => Array.Empty<byte>()));
        }
    }
}
