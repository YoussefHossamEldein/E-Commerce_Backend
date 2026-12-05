using AutoMapper;
using E_Commerce.Application.DTOs.Identity;
using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Profiles
{
    public class OrdersProfile : Profile

    {
        public OrdersProfile()
        {

            CreateMap<AddressDto, OrderAddress>().ReverseMap();
            CreateMap<Order, OrderDto>()
                .ForMember(dst => dst.DeliveryMethod, opt => opt.MapFrom(src => src.DeliveryMethod.ShortName))
                .ForMember(dst => dst.DeliveryMethodCost, opt => opt.MapFrom(src => src.DeliveryMethod.Cost));
            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(dst => dst.PictureUrl, opt => opt.MapFrom<OrderItemPictureUrlResolver>())
                .ForMember(dst => dst.ProductName, opt => opt.MapFrom(src => src.Product.ProductName))
                .ForMember(dst => dst.ProductId, opt => opt.MapFrom(src => src.Product.ProductId));
            CreateMap<DeliveryMethod, DeliveryMethodDto>();
        }
    }
}
