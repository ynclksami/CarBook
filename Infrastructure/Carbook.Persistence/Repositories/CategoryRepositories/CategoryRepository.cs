using Carbook.Persistence.Context;
using CarBook.Application.Interfaces.CategoryInterfaces;
using CarBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Carbook.Persistence.Repositories.CategoryRepositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly CarbookContext _context;
        public CategoryRepository(CarbookContext context)
        {
            _context = context;
        }
        public List<Blog> GetBlogListByCategoryId(int categoryid)
        {
            // Kategoriye göre bloglarını alırken, ilişkili Author ve Category verilerini de dahil et
            var values = _context.Blogs
                                 .AsNoTracking() // Performans için
                                 .Where(x => x.CategoryId == categoryid) // AuthorId'ye göre filtreleme
                                 .Include(x => x.Author) // Yazar bilgisini dahil et
                                 .Include(x => x.Category) // Kategori bilgisini dahil et
                                 .Include(x=>x.Comments)
                                 .OrderByDescending(x => x.CreatedDate) // En yeni blogları önce al
                                 .ToList();

            return values;
        }

        public List<Category> GetCategoryListWithBlogCount()
        {
            var values = _context.Categories.Include(x => x.Blogs).ToList();
            return values;
        }
    }
}
