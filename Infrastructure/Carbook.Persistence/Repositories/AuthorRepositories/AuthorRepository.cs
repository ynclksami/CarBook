using Carbook.Persistence.Context;
using CarBook.Application.Interfaces.AuthorInterfaces;
using CarBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Carbook.Persistence.Repositories.AuthorRepositories
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly CarbookContext _context;
        public AuthorRepository(CarbookContext context)
        {
            _context = context;
        }
        public List<Blog> GetBlogListByAuthorId(int authorId)
        {
            // Yazarın bloglarını alırken, ilişkili Author ve Category verilerini de dahil et
            var values = _context.Blogs
                                 .AsNoTracking() // Performans için
                                 .Where(x => x.AuthorId == authorId) // AuthorId'ye göre filtreleme
                                 .Include(x => x.Author) // Yazar bilgisini dahil et
                                 .Include(x => x.Category) // Kategori bilgisini dahil et
                                 .OrderByDescending(x => x.CreatedDate) // En yeni blogları önce al
                                 .ToList();

            return values;
        }
    }
}
