using Carbook.Persistence.Context;
using CarBook.Application.Interfaces.ReviewInterfaces;
using CarBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Carbook.Persistence.Repositories.ReviewRepositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly CarbookContext _context;
        public ReviewRepository(CarbookContext context)
        {
            _context = context;
        }
        public List<Review> GetReviewListByCarId(int id)
        {
            var values = _context.Reviews.Where(x => x.CarId == id).Include(x => x.Car).ToList();
            return values;
        }
    }
}
