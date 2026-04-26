using Api.Dtos;
using Api.Dtos.Client;
using API.Dal.Entities;
using API.Dtos.ClientMontlyReports;
using AutoMapper;

namespace API.Helper.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ClientPersonalDetailsCreateReq, AppClient>();
            CreateMap<ClientPersonalDetailsUpdateReq, AppClient>();

            CreateMap<ClientBankCreateReq, AppClientBank>();
            CreateMap<ClientBankUpdateReq, AppClientBank>();

            CreateMap<ClientContactUpdateReq, AppClientContact>();
            CreateMap<ClientContactCreateReq, AppClientContact>();

            CreateMap<ClientMikdamotEmployeUpdateReq, AppClientMikdamotEmploye>();
            CreateMap<ClientMikdamotEmployeCreateeReq, AppClientMikdamotEmploye>();

            CreateMap<ClientMontlyReportsUpdateReq, AppClientMonthlyReport>();
            CreateMap<ClientMontlyReportsCreateReq, AppClientMonthlyReport>();

            CreateMap<ClientAnnualReportsUpdateReq, AppClientAnnualReport>();
            CreateMap<ClientAnnualReportsCreateReq, AppClientAnnualReport>();

            CreateMap<TaskCreateReq, AppClientAnnualReport>();
            CreateMap<TaskUpdateReq, AppClientAnnualReport>();
        }
    }
}
