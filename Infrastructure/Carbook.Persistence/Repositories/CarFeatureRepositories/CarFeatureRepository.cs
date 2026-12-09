using Carbook.Persistence.Context;
using CarBook.Application.Interfaces.CarFeatureInterfaces;
using CarBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Carbook.Persistence.Repositories.CarFeatureRepositories
{
    public class CarFeatureRepository : ICarFeatureRepository
    {
        private readonly CarbookContext _context;
        public CarFeatureRepository(CarbookContext context)
        {
            _context = context;
        }
        public void ChangeCarFeatureAvaiableToFalse(int id)
        {
            var values = _context.CarFeatures.Where(x => x.CarFeatureId == id).FirstOrDefault();
            values.Available = false;
            _context.SaveChanges();
        }
        public void ChangeCarFeatureAvaiableToTrue(int id)
        {
            var values = _context.CarFeatures.Where(x => x.CarFeatureId == id).FirstOrDefault();
            values.Available = true;
            _context.SaveChanges();
        }
        public void CreateCarFeatureByCarId(CarFeature carFeature)
        {
            _context.CarFeatures.Add(carFeature);
            _context.SaveChanges();
        }
        public List<CarFeature> GetCarFeatureListByCarId(int id)
        {
            //var values = _context.CarFeatures.Where(x => x.CarId == id).Include(x => x.Feature).Include(x => x.Car).ToList();
            //return values;
            //car tablosunu kullanmayacaksak
            var values = _context.CarFeatures
                .AsNoTracking() // Performansı artırır
                .Where(x => x.CarId == id)
                .Include(x => x.Feature) // Gerekliyse bırak
                .ToList();

            return values;
        }
    }
}
