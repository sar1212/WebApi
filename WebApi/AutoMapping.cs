using AutoMapper;
using DTOs;
using Entity;

namespace WebApi
{
    public class AutoMapping : Profile
    {
        public AutoMapping()
        {
            CreateMap<Category, CategoryDTO>();

            CreateMap<ProductFilterDTO, ProductFilter>();
            CreateMap<Product, ProductDTOResponse>()
                .ForCtorParam(nameof(ProductDTOResponse.CategoryName), opt => opt.MapFrom(src => src.Category.CategoryName));
            CreateMap<ProductsPage, ProductsPageDTO>();

            CreateMap<LogInUserDTO, LoginUser>();
            CreateMap<UserDTORequest, User>();
            CreateMap<User, UserDTOResponse>();

            CreateMap<OrderDTORequest, Order>();
            CreateMap<Order, OrderDTOResponse>();
            CreateMap<OrderItemDTORequest, OrderItem>();
            CreateMap<OrderItem, OrderItemDTOResponse>()
                .ForCtorParam(nameof(OrderItemDTOResponse.ProductName), opt => opt.MapFrom(src => src.Product.ProductName));
        }
    }
}
