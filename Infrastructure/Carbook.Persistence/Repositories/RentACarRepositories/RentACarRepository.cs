using Carbook.Persistence.Context;
using CarBook.Application.Interfaces.RentACarInterfaces;
using CarBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Carbook.Persistence.Repositories.RentACarRepositories
{
    public class RentACarRepository : IRentACarRepository
    {
        private readonly CarbookContext _context;
        public RentACarRepository(CarbookContext context)
        {
            _context = context;
        }
        public async Task<List<RentACar>> GetByFilterAsync(Expression<Func<RentACar, bool>> filter)
        {
            var values = await _context.RentACars.Where(filter).Include(x => x.Car).ThenInclude(x => x.CarPricings).Include(x => x.Car).ThenInclude(x => x.Brand).Include(x => x.Location).ToListAsync(); //Burada filtrerdan gelen şart sorgu olarak gönderiliyor.
            return values;
        }
    }
}
