using AutoMapper;
using Business.Dtos.CategoryDtos;
using Business.Dtos.CustomerDtos;
using Business.Dtos.OrderDtos;
using Business.Dtos.ProductDtos;
using Entity.Common.Models;

namespace Business.Mappers;

public class MapperProfile : Profile
{
    public MapperProfile()
    {
        CreateMap<CreateProductDto, Product>();
        CreateMap<UpdateProductDto, Product>();
        CreateMap<Product, ProductResponseDto>().ReverseMap();

        CreateMap<CreateCategoryDto, Category>();
        CreateMap<UpdateCategoryDto, Category>();
        CreateMap<Category, CategoryResponseDto>().ReverseMap();

        CreateMap<CreateCustomerDto, Customer>();
        CreateMap<UpdateCustomerDto, Customer>();
        CreateMap<Customer, CustomerResponseDto>().ReverseMap();

        CreateMap<CreateOrderDto, Order>();
        CreateMap<UpdateOrderDto, Order>();
        CreateMap<Order, OrderResponseDto>().ReverseMap();
    }
}
