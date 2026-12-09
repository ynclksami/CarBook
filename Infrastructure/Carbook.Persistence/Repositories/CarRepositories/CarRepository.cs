using Carbook.Persistence.Context;
using CarBook.Application.Interfaces.CarInterfaces;
using CarBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Carbook.Persistence.Repositories.CarRepositories
{
    public class CarRepository : ICarRepository
    {
        private readonly CarbookContext _context;
        public CarRepository(CarbookContext context)
        {
            _context = context;
        }
        public Car GetCarById(int id)
        {
            //var value = _context.Cars.Where(x => x.CarId == id).Include(x => x.Brand).Include(x => x.RentACarProcesses).Include(x => x.RentACars).FirstOrDefault();
            //return value;
            var value = _context.Cars
            .Include(x => x.Brand)
            .Include(x => x.RentACarProcesses)
            .Include(x => x.RentACars)
             .FirstOrDefault(x => x.CarId == id); // Where yerine direkt FirstOrDefault içinde filtreleme
            return value;
        }
        //public List<Car> GetCarLast5WithBrand()
        //{
        //    var values = _context.Cars.Include(x => x.Brand).Include(x => x.CarPricings).ThenInclude(x => x.Pricing).OrderByDescending(x => x.CarId).Take(5).ToList();
        //    return values;// bu sorgu yok prince alamıyor diğer carpricingrepository alabildik.
        //    //Arabalar (Cars) tablosundan ilk 5 kaydı almak
        //    // Her arabanın markasını(Brand) da getirmek
        //    //Her arabanın fiyatlandırma bilgilerini(CarPricings) ve onunla ilişkili fiyat detaylarını(Pricing) da yüklemek
        //    //Sonuçları CarId'ye göre büyükten küçüğe sıralamak
        //    //Include → İlk seviyedeki ilişkili verileri yükler.
        //    //ThenInclude → Include ile getirilen tablonun alt ilişkili verilerini de yükler.
        //    //var values = _context.Cars.Include(x => x.Brand).Take(5).Include(x=>x.CarPricings).ThenInclude(x=>x.Pricing).OrderByDescending(x => x.CarId).ToList(); yazılan kod bu
        //}
        public List<Car> GetCarListWithBrands()
        {
            var values = _context.Cars.Include(x => x.Brand).ToList();
            return values;
        }
    }
}
