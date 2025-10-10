using AutoMapper;
using PatientManagement.Data;
using PatientManagement.Model;

namespace PatientManagement.Helpers
{
    public class ApplicationMapper : Profile
    {
        public ApplicationMapper()
        {
            CreateMap<Patient, PatientModel>().ReverseMap().
                ForMember(dest => dest.Id, opt => opt.Ignore()).
                ForMember(dest => dest.CreatedDate, opt => opt.Ignore());
        }
    }
}
