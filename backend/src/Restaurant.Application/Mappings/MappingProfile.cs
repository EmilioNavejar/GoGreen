using AutoMapper;
using Restaurant.Application.DTOs;
using Restaurant.Domain.Entities;

namespace Restaurant.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            ProductMapping();
            OrderMapping();
            TableMapping();
            UserMaping();
            CashRegisterMapping();
            IngredientMapping();
            RecipeMapping();
            ModifierGroupMapping();
        }


        public void ProductMapping()
        {
            CreateMap<CreateProductDTO, Product>();
            CreateMap<Product, ProductDTO>();
            CreateMap<UpdateProductDTO, Product>();
        }

        public void OrderMapping()
        {
            CreateMap<CreateOrderDTO, Order>()
      .ForMember(dest => dest.OrderDetails, opt => opt.MapFrom(src => src.Items));

            CreateMap<CreateOrderDetailDTO, OrderDetail>();

            CreateMap<Order, OrderDTO>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.TableName, opt => opt.MapFrom(src => src.Table.Name))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedDate))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderDetails));

            CreateMap<OrderDetail, OrderDetailDTO>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Product.Price))
                .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.Product.Category));
        }

        public void TableMapping()
        {
            CreateMap<Table, TableDTO>();
            CreateMap<CreateTableDTO, Table>();
        }

        public void UserMaping()
        {
            CreateMap<User, UserDTO>()
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()));
        }

        public void CashRegisterMapping()
        {
            CreateMap<CashRegister, CashRegisterDTO>()
               .ForMember(dest => dest.CashierName, opt => opt.MapFrom(src => src.User != null ? src.User.Name : "Usuario Desconocido"));
        }

        private void IngredientMapping()
        {
            CreateMap<Ingredient, IngredientDTO>().ReverseMap();
            CreateMap<CreateIngredientDTO, Ingredient>();
        }

        private void RecipeMapping()
        {
            CreateMap<RecipeDetail, RecipeDetailDTO>()
                .ForMember(dest => dest.IngredientName, opt => opt.MapFrom(src => src.Ingredient.Name))
                .ForMember(dest => dest.UnitOfMeasure, opt => opt.MapFrom(src => src.Ingredient.UnitOfMeasure));
        }


        private void ModifierGroupMapping()
        {
            CreateMap<ModifierOption, ModifierOptionDTO>();
            CreateMap<ModifierGroup, ModifierGroupDTO>();
            CreateMap<ModifierGroupDTO, ModifierGroup>();
            CreateMap<ModifierOptionDTO, ModifierOption>();
        }
    }
}