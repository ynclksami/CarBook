using Carbook.Persistence.Context;
using CarBook.Application.Interfaces.CarPricingInterfaces;
using CarBook.Application.Models;
using CarBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Carbook.Persistence.Repositories.CarPricingRepositories
{
    public class CarPricingRepository : ICarPricingRepository
    {
        private readonly CarbookContext _context;
        public CarPricingRepository(CarbookContext context)
        {
            _context = context;
        }
        public List<CarPricing> GetCarLast5WithAllInfo()
        {
            //Tabloda tarih olsaydı tarihe göre  sıralayabilirdik.
            // Her arabanın sadece ilk fiyatını alıyoruz (örnek olarak PricingId == 1 olanı alabilirsin)
            var values = _context.CarPricings
                .Include(x => x.Car).ThenInclude(x => x.Brand)
                .Include(x => x.Pricing)
                .Where(x => x.PricingId == 1) // örneğin günlük fiyat
                .OrderByDescending(x => x.CarId)
                .Take(5)
                .ToList();

            return values;
        }

        public List<CarPricing> GetCarPricingsByCarId(int carId)
        {
            return _context.CarPricings
                .Include(x => x.Car).ThenInclude(c => c.Brand)
                .Include(x => x.Pricing)
                .Where(x => x.CarId == carId)
                .ToList();
        }

        public List<CarPricing> GetCarPricingWithAllInfo()
        {
            // Her arabanın sadece ilk fiyatını alıyoruz (örnek olarak PricingId == 1 olanı alabilirsin)
            var values = _context.CarPricings
                .Include(x => x.Car).ThenInclude(x => x.Brand)
                .Include(x => x.Pricing)
                .Where(x => x.PricingId == 1) // örneğin günlük fiyat
                .OrderByDescending(x => x.CarId)
                .ToList();

            return values;
        }
        public List<CarPricing> GetCarPricingWithTimePeriod()
        {
            throw new NotImplementedException();
        }
        public List<CarPricingViewModel> GetCarPricingWithTimePeriod1()
        {
            //PIVOT kullanarak fiyatları PricingID’ye göre sütunlara ayırıp bir sorgu çalıştırıyor
            //kodu değiştiriyorum
            var values = new List<CarPricingViewModel>();
            using (var connection = _context.Database.GetDbConnection())
            {
                connection.Open(); // Güvenli bağlantı açma
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
                SELECT * FROM 
                (SELECT Model, Name, CoverImageUrl, PricingID, Price 
                FROM CarPricings 
                INNER JOIN Cars ON Cars.CarID = CarPricings.CarId 
                INNER JOIN Brands ON Brands.BrandID = Cars.BrandID) AS SourceTable
                PIVOT (SUM(Price) FOR PricingID IN ([1], [2], [3])) AS PivotTable;";

                    command.CommandType = System.Data.CommandType.Text;
                    //using ile bağlantı otomatik kapandı.
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            values.Add(new CarPricingViewModel
                            {
                                Brand = reader["Name"].ToString(),
                                Model = reader["Model"].ToString(),
                                CoverImageUrl = reader["CoverImageUrl"].ToString(),
                                Amounts = new List<decimal>
                        {
                                    //DBNull.Value boş veri hatalarını önledi Kod okunabirliği arttı
                            reader["1"] != DBNull.Value ? Convert.ToDecimal(reader["1"]) : 0,
                            reader["2"] != DBNull.Value ? Convert.ToDecimal(reader["2"]) : 0,
                            reader["3"] != DBNull.Value ? Convert.ToDecimal(reader["3"]) : 0
                        }
                            });
                        }
                    }
                }
            }

            return values;
            //List<CarPricingViewModel> values = new List<CarPricingViewModel>();
            //using (var command = _context.Database.GetDbConnection().CreateCommand())
            //{
            //    command.CommandText = "Select * From (Select Model,Name,CoverImageUrl,PricingID,Price From CarPricings Inner Join Cars On Cars.CarID=CarPricings.CarId Inner Join Brands On Brands.BrandID=Cars.BrandID) As SourceTable Pivot (Sum(Price) For PricingID In ([1],[2],[3])) as PivotTable;";
            //    command.CommandType = System.Data.CommandType.Text;
            //    _context.Database.OpenConnection();
            //    using (var reader = command.ExecuteReader())
            //    {
            //        while (reader.Read())
            //        {
            //            CarPricingViewModel carPricingViewModel = new CarPricingViewModel()
            //            {
            //                Brand = reader["Name"].ToString(),
            //                Model = reader["Model"].ToString(),
            //                CoverImageUrl = reader["CoverImageUrl"].ToString(),
            //                Amounts = new List<decimal>
            //                {
            //                    Convert.ToDecimal(reader["1"]),
            //                    Convert.ToDecimal(reader["2"]),
            //                    Convert.ToDecimal(reader["3"])
            //                }
            //            };
            //            values.Add(carPricingViewModel);
            //        }
            //    }
            //    _context.Database.CloseConnection();
            //    return values;
            //}
        }
    }
}
