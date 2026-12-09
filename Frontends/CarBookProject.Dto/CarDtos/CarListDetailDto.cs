using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBookProject.Dto.CarDtos
{
    public class CarListDetailDto
    {
        public int CarId { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; }
        public string Model { get; set; }
        public string CoverImageUrl { get; set; }
        public string Fuel { get; set; }
        public string PricingName { get; set; }
        public decimal PricingAmount { get; set; }
        public string Description { get; set; }
    }
}
