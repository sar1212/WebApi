using AutoMapper;
using Entity;
using DTOs;
namespace WebApi
{
    public class AutoMapping:Profile
    {
        public AutoMapping()
        {
            CreateMap<Category, CategoryDTO>().ReverseMap();
            CreateMap<Product, ProductDTOResponse>().ForCtorParam("CategoryName",opt=> opt.MapFrom(src=>src.Category.CategoryName)).ReverseMap();
            CreateMap<User, UserDTOResponse>().ReverseMap();
            CreateMap<UserDTORequest, User>().ReverseMap();
            CreateMap<LogInUserDTO, LoginUser>().ReverseMap();
            CreateMap<Order, OrderDTOResponse>().ReverseMap();
            CreateMap<Order, OrderDTORequest>().ReverseMap();
            CreateMap<OrderItem, OrderDTOResponse>().ForCtorParam("ProductName", opt => opt.MapFrom(src => src.Product.ProductName)).ReverseMap();
            CreateMap<OrderItem, OrderDTORequest>().ReverseMap();

        }
    }
}
