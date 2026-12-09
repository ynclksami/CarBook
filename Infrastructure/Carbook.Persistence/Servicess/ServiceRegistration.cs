using Carbook.Persistence.Context;
using CarBook.Application.Interfaces.CarInterfaces;
using CarBook.Application.Interfaces.CarPricingInterfaces;
using CarBook.Application.Interfaces.CategoryInterfaces;
using CarBook.Application.Interfaces.ContactInterfaces;
using CarBook.Application.Interfaces.Repositories;
using Carbook.Persistence.Repositories.CarPricingRepositories;
using Carbook.Persistence.Repositories.CarRepositories;
using Carbook.Persistence.Repositories.CategoryRepositories;
using Carbook.Persistence.Repositories.ContactRepositories;
using Carbook.Persistence.Repositories.GenericRepository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CarBook.Application.Interfaces.BlogInterfaces;
using Carbook.Persistence.Repositories.BlogRepositories;
using CarBook.Application.Interfaces.CarFeatureInterfaces;
using Carbook.Persistence.Repositories.CarFeatureRepositories;
using CarBook.Application.Interfaces.CommentInterfaces;
using Carbook.Persistence.Repositories.CommentRepositories;
using CarBook.Application.Interfaces.RentACarInterfaces;
using Carbook.Persistence.Repositories.RentACarRepositories;
using CarBook.Application.Interfaces.ReservationInterfaces;
using Carbook.Persistence.Repositories.ReservationRepositories;
using CarBook.Application.Interfaces.ReviewInterfaces;
using Carbook.Persistence.Repositories.ReviewRepositories;
using CarBook.Application.Interfaces.StatisticInterfaces;
using Carbook.Persistence.Repositories.StatisticRepositories;
using CarBook.Application.Interfaces.TagBlogInterfaces;
using Carbook.Persistence.Repositories.TagBlogRepositories;
using CarBook.Application.Interfaces.AuthorInterfaces;
using Carbook.Persistence.Repositories.AuthorRepositories;

namespace Carbook.Persistence.Servicess
{
    public static class ServiceRegistration
    {
        public static void AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
        {
            #region InterfacesClass

            services.AddScoped(typeof(IRepository<>), typeof(Repository<>)); //** Typeof ile Repository sınıfını  tanımlıyoruz.
            services.AddScoped(typeof(ICarRepository), typeof(CarRepository));
            services.AddScoped(typeof(IBlogRepository), typeof(BlogRepository));
            services.AddScoped(typeof(ICarPricingRepository), typeof(CarPricingRepository));
            services.AddScoped(typeof(ICommentRepository), typeof(CommentRepository));
            services.AddScoped(typeof(ITagBlogRepository), typeof(TagBlogRepository));
            services.AddScoped(typeof(IContactRepository), typeof(ContactRepository));
            services.AddScoped(typeof(IStatisticRepository), typeof(StatisticRepository));
            services.AddScoped(typeof(IRentACarRepository), typeof(RentACarRepository));
            services.AddScoped(typeof(IReservationRepository), typeof(ReservationRepository));
            services.AddScoped(typeof(ICategoryRepository), typeof(CategoryRepository));
            services.AddScoped(typeof(ICarFeatureRepository), typeof(CarFeatureRepository));
            services.AddScoped(typeof(IReviewRepository), typeof(ReviewRepository));
            services.AddScoped(typeof(IAuthorRepository), typeof(AuthorRepository));
            services.AddScoped<CarbookContext>();

            #endregion
        }
    }
}
