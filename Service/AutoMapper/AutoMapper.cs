using AutoMapper;
using Core.Entatity;
using Service.ViewModel.Entatity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.AutoMapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ClassViewModel, ClassModel>().ReverseMap();
           

        }
    }
}
