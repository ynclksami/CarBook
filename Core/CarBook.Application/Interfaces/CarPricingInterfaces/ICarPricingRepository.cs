using CarBook.Application.Models;
using CarBook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Interfaces.CarPricingInterfaces
{
    public interface ICarPricingRepository
    {
        public List<CarPricing> GetCarPricingWithAllInfo();
        public List<CarPricing> GetCarPricingWithTimePeriod();
        public List<CarPricingViewModel> GetCarPricingWithTimePeriod1();
        public List<CarPricing> GetCarLast5WithAllInfo();
        public List<CarPricing> GetCarPricingsByCarId(int carId);
    }
}
