using Carbook.Persistence.Context;
using CarBook.Application.Interfaces.StatisticInterfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Carbook.Persistence.Repositories.StatisticRepositories
{
    public class StatisticRepository : IStatisticRepository
    {
        private readonly CarbookContext _context;
        public StatisticRepository(CarbookContext context)
        {
            _context = context;
        }
        public int GetAuthorCount()
        {
            var value = _context.Authors.Count();
            return value;
        }
        public decimal? GetAvgRentPriceForDaily()
        {
            var avgPrice = _context.CarPricings
           .Where(cp => cp.Pricing.Name == "Günlük")
           .Select(cp => (decimal?)cp.Price)
           .Average();

            return avgPrice;
        }

        public decimal? GetAvgRentPriceForMonthly()
        {
            var avgPrice = _context.CarPricings
            .Where(cp => cp.Pricing.Name == "Aylık")
            .Select(cp => (decimal?)cp.Price)
            .Average();

            return avgPrice;
        }

        public decimal? GetAvgRentPriceForWeekly()
        {
            var avgPrice = _context.CarPricings
          .Where(cp => cp.Pricing.Name == "Haftalık")
          .Select(cp => (decimal?)cp.Price)
          .Average();

            return avgPrice;
        }
        public int GetBlogCount()
        {
            var value = _context.Blogs.Count();
            return value;
        }
        public int GetBrandCount()
        {
            var value = _context.Brands.Count();
            return value;
        }
        public string GetBrandNameByMaxCar()
        {
            //select Top(1) Brands.Name,Count(*) as 'ToplamArac' from cars inner join Brands on Cars.BrandId = Brands.BrandId group by Brands.Name Order By ToplamArac Desc
            var values = _context.Cars.GroupBy(x => x.BrandId).
                Select(y => new
                {
                    BrandId = y.Key,
                    Count = y.Count()
                }).OrderByDescending(z => z.Count).Take(1).FirstOrDefault();

            var brandName = _context.Brands.Where(x => x.BrandId == values.BrandId).Select(x => x.Name).FirstOrDefault();
            return brandName;
        }
        public string GetCarBrandAndModelByCheapestRentPriceDaily()
        {
            var pricingId = _context.Pricings
        .Where(x => x.Name == "Günlük")
        .Select(x => x.PricingId)
        .FirstOrDefault();

            var result = (from cp in _context.CarPricings
                          where cp.PricingId == pricingId
                          orderby cp.Price ascending
                          select new
                          {
                              cp.Price,
                              BrandName = cp.Car.Brand.Name,
                              cp.Car.Model
                          }).FirstOrDefault();

            return result != null ? $"{result.BrandName} {result.Model}" : "Araç bulunamadı";
        }
        public string GetCarBrandAndModelByMostExpensiveRentPriceDaily()
        {
            var pricingId = _context.Pricings
        .Where(x => x.Name == "Günlük")
        .Select(x => x.PricingId)
        .FirstOrDefault();

            var result = (from cp in _context.CarPricings
                          where cp.PricingId == pricingId
                          orderby cp.Price descending
                          select new
                          {
                              cp.Price,
                              cp.Car.Brand.Name,
                              cp.Car.Model
                          }).FirstOrDefault();

            return result != null ? $"{result.Name} {result.Model}" : "Araç bulunamadı";
        }
        public int GetCarCount()
        {
            var value = _context.Cars.Count();
            return value;
        }
        public int GetCarCountByFuelElectric()
        {
            var value = _context.Cars.Where(x => x.Fuel == "Elektrik").Count();
            return value;
        }
        public int GetCarCountByFuelGasolineOrDiesel()
        {
            var value = _context.Cars.Where(x => x.Fuel == "Benzin" || x.Fuel == "Dizel").Count();
            return value;
        }
        public int GetCarCountByKmSmallerThen10000()
        {
            var value = _context.Cars.Where(x => x.Km <= 10000).Count();
            return value;
        }
        public int GetCarCountByTransmissionAuto()
        {
            var value = _context.Cars.Where(x => x.Transmission == "Otomatik").Count();
            return value;
        }
        public int GetLocationCount()
        {
            var value = _context.Locations.Count();
            return value;
        }
        public string GetMostHaveCommentBlog()
        {
            var values = _context.Comments.GroupBy(x => x.BlogId).
            Select(y => new
            {
                BlogId = y.Key,
                Count = y.Count()
            }).OrderByDescending(z => z.Count).Take(1).FirstOrDefault();

            var blogTitle = _context.Blogs.Where(x => x.BlogId == values.BlogId).Select(x => x.Title).FirstOrDefault();
            return blogTitle;
        }
    }
}
