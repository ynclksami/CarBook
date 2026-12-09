using Carbook.Persistence.Context;
using CarBook.Application.Interfaces.AppUserInterfaces;
using CarBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Carbook.Persistence.Repositories.AppUserRepositories
{
    public class AppUserRepository : IAppUserRepository
    {
        private readonly CarbookContext _context;
        public AppUserRepository(CarbookContext context)
        {
            _context = context;
        }
        public async Task<List<AppUser>> GetByFilterAsync(Expression<Func<AppUser, bool>> filter)
        {
            var values = await _context.AppUsers.Where(filter).ToListAsync(); //Burada filtrerdan gelen şart sorgu olarak gönderiliyor.
            return values;
        }
    }
}
