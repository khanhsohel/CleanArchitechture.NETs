using Application_Layer.Features.Product.Commands;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.Mappings
{
    public class MappingProfile : Profile
    {
        //Yaha Hume models ki mapping karte hai 
        public MappingProfile()
        {
            CreateMap<CreateProductCommand , Domain_Layer.Entities.Product>();


        }

    }
}
