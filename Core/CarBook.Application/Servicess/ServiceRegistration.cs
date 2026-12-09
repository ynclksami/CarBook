using CarBook.Application.Features.CQRS.Handlers.AboutHandlers;
using CarBook.Application.Features.CQRS.Handlers.BannerHandlers;
using CarBook.Application.Features.CQRS.Handlers.BrandHandlers;
using CarBook.Application.Features.CQRS.Handlers.CarHandlers;
using CarBook.Application.Features.CQRS.Handlers.CategoryHandlers;
using CarBook.Application.Features.CQRS.Handlers.ContactHandlers;
using CarBook.Application.Features.Mediator.Handlers.BlogHandlers;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace CarBook.Application.Servicess
{
    public static class ServiceRegistration
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            #region CQRSHandlers

            //About
            services.AddScoped<GetAboutQueryHandler>();
            services.AddScoped<GetAboutByIdQueryHandler>();
            services.AddScoped<CreateAboutCommandHandler>();
            services.AddScoped<UpdateAboutCommandHandler>();
            services.AddScoped<DeleteAboutCommandHandler>();

            //Banner
            services.AddScoped<GetBannerQueryHandler>();
            services.AddScoped<GetBannerByIdQueryHandler>();
            services.AddScoped<CreateBannerCommandHandler>();
            services.AddScoped<UpdateBannerCommandHandler>();
            services.AddScoped<DeleteBannerCommandHandler>();

            //Brand
            services.AddScoped<GetBrandQueryHandler>();
            services.AddScoped<GetBrandByIdQueryHandler>();
            services.AddScoped<CreateBrandCommandHandler>();
            services.AddScoped<UpdateBrandCommandHandler>();
            services.AddScoped<DeleteBrandCommandHandler>();

            //Car
            services.AddScoped<GetCarQueryHandler>();
            services.AddScoped<GetCarByIdQueryHandler>();
            services.AddScoped<CreateCarCommandHandler>();
            services.AddScoped<UpdateCarCommandHandler>();
            services.AddScoped<DeleteCarCommandHandler>();
            services.AddScoped<GetCarWithBrandQueryHandler>();
            services.AddScoped<GetCarLast5WithBrandQueryHandler>();
            services.AddScoped<GetCarWithPricingQueryHandler>();

            //Category
            services.AddScoped<GetCategoryQueryHandler>();
            services.AddScoped<GetCategoryByIdQueryHandler>();
            services.AddScoped<CreateCategoryCommandHandler>();
            services.AddScoped<UpdateCategoryCommandHandler>();
            services.AddScoped<DeleteCategoryCommandHandler>();
            services.AddScoped<GetCategoryWithBlogCountQueryHandler>();

            //Contact
            services.AddScoped<GetContactQueryHandler>();
            services.AddScoped<GetContactByIdQueryHandler>();
            services.AddScoped<CreateContactCommandHandler>();
            services.AddScoped<UpdateContactCommandHandler>();
            services.AddScoped<DeleteContactCommandHandler>();
            services.AddScoped<GetContactWithCategoryQueryHandler>();

            //Blog
            services.AddScoped<GetBlogQueryHandler>();
            services.AddScoped<GetBlogByIdQueryHandler>();
            services.AddScoped<CreateBlogCommandHandler>();
            services.AddScoped<UpdateBlogCommandHandler>();
            services.AddScoped<DeleteBlogCommandHandler>();
            services.AddScoped<GetBlogWithAllInfoByIdQueryHandler>();
            services.AddScoped<GetBlogLast3WithAllInfoQueryHandler>();
            services.AddScoped<GetBlogWithAllInfoQueryHandler>();

            #endregion 
            services.AddMediatR(configuration =>
            {
                configuration.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());

            });
        }
    }
}
