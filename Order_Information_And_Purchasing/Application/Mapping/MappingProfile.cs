using AutoMapper;
using Order_Information_And_Purchasing.Application.DTO.CustomerDTO;
using Order_Information_And_Purchasing.Application.DTO.OrderDetailDTO;
using Order_Information_And_Purchasing.Application.DTO.OrderDTO;
using Order_Information_And_Purchasing.Application.DTO.ProductDTO;
using Order_Information_And_Purchasing.Model;
using System.Data;

namespace Order_Information_And_Purchasing.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //===============
            //**CUSTOMER**
            //===============
            CreateMap<CreateCustomerDTO, Customer>().ReverseMap();
            CreateMap<Customer, ResponseCustomerDTO>().ReverseMap();
            CreateMap<UpdateCustomerDTO, Customer>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) =>
                srcMember != null &&
                srcMember.ToString() != "string" &&
                srcMember.ToString() != "" &&
                srcMember.ToString() != "0"));

            //===============
            //**ORDER**
            //===============
            CreateMap<CreateOrderDTO, Order>()
                .ForMember(dest => dest.OrderDetails, opt => opt.MapFrom(src => src.OrderDetailItems)).ReverseMap();
            CreateMap<Order, ResponseOrderDTO>()
                .ForMember(dest => dest.OrderDetailItems, opt => opt.MapFrom(src => src.OrderDetails)).ReverseMap();
            CreateMap<UpdateOrderDTO, Order>().ReverseMap();

            //===============
            //**PRODUCT**
            //===============
            CreateMap<CreateProductDTO, Product>().ReverseMap();
            CreateMap<Product, ResponseProductDTO>().ReverseMap();
            CreateMap<UpdateProductDTO, Product>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) =>
                srcMember != null &&
                srcMember.ToString() != "string" &&
                srcMember.ToString() != "" &&
                srcMember.ToString() != "0"));

            //===============
            //**ORDER DETAİL**
            //===============
            CreateMap<CreateOrderDetailDTO, OrderDetail>().ReverseMap();
            CreateMap<OrderDetail, ResponseOrderDetailDTO>().ReverseMap();
        }
    }
}
