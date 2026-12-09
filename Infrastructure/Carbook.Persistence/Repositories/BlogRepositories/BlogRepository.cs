using Carbook.Persistence.Context;
using CarBook.Application.Interfaces.BlogInterfaces;
using CarBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace Carbook.Persistence.Repositories.BlogRepositories
{
    public class BlogRepository : IBlogRepository
    {
        private readonly CarbookContext _context;
        public BlogRepository(CarbookContext context)
        {
            _context = context;
        }
        public List<Blog> GetBlogLast3WithAllInfo()
        {
            //var value = _context.Blogs.Include(x => x.Category).Include(x => x.Author).Include(x => x.Comments).OrderByDescending(x => x.BlogId).Take(3).ToList();
            //return value;
            var values = _context.Blogs
                .AsNoTracking() // Performans için takip edilmeyen sorgu
                .Include(x => x.Category)
                .Include(x => x.Author)
                .Include(x => x.Comments.OrderByDescending(c => c.CreatedDate).Take(5)) // Sadece son 5 yorumu al
                .OrderByDescending(x => x.CreatedDate) // ID yerine CreatedDate kullan
                .Take(3)
                .ToList();

            return values;
        }

        public List<Blog> GetBlogListWithAllInfo()
        {
            //var values = _context.Blogs.Include(x => x.Category).Include(x => x.Author).Include(x => x.Comments).ToList();
            //return values;
            var values = _context.Blogs
             .AsNoTracking() // Performans için takip edilmez
             .Include(x => x.Category)
             .Include(x => x.Author)
             .Include(x => x.Comments.OrderByDescending(c => c.CreatedDate).Take(5)) // Sadece son 5 yorumu al
             .OrderByDescending(x => x.CreatedDate) // Yeni blogları önce getir
             .ToList();

            return values;

            //DTO kullanılırsa belirli alanlar seçilmek istenirse
            //     var values = _context.Blogs
            //.AsNoTracking()
            //.OrderByDescending(x => x.CreatedDate)
            //.Select(x => new BlogDto
            //{
            //    BlogId = x.BlogId,
            //    Title = x.Title,
            //    CategoryName = x.Category.Name,
            //    AuthorName = x.Author.Name,
            //    CreatedDate = x.CreatedDate,
            //    CommentCount = x.Comments.Count // Yorum sayısını getir
            //})
            //.ToList();

            //     return values;
        }
        public Blog GetBlogWithAllInfoById(int id)
        {
            //var value = _context.Blogs.Where(x => x.BlogId == id).Include(x => x.Category).Include(x => x.Comments).Include(x => x.Author).FirstOrDefault();
            //return value;
            //  BlogId benzersiz olduğu için(Primary Key), SingleOrDefault() kullanmak daha doğru olur.
            //   FirstOrDefault(), ID benzersiz olsa bile ilk bulduğu kaydı döndürür, SingleOrDefault() ise ID’nin birden fazla eşleşmesini engeller.
            var value = _context.Blogs
       .AsNoTracking() // Performansı artırmak için
       .Include(x => x.Category)
       .Include(x => x.Author)
       .Include(x => x.Comments.OrderByDescending(c => c.CreatedDate).Take(5)) // Sadece son 5 yorumu al
       .SingleOrDefault(x => x.BlogId == id);

            return value;
            //Dto kullanımı
            //    public BlogDto GetBlogWithAllInfoById(int id)
            //{
            //    var value = _context.Blogs
            //        .AsNoTracking()
            //        .Where(x => x.BlogId == id)
            //        .Select(x => new BlogDto
            //        {
            //            BlogId = x.BlogId,
            //            Title = x.Title,
            //            Content = x.Content,
            //            CategoryName = x.Category.Name,
            //            AuthorName = x.Author.Name,
            //            CreatedDate = x.CreatedDate,
            //            Comments = x.Comments.OrderByDescending(c => c.CreatedDate).Take(5)
            //                .Select(c => new CommentDto
            //                {
            //                    CommentText = c.Text,
            //                    CreatedDate = c.CreatedDate
            //                })
            //                .ToList()
            //        })
            //        .SingleOrDefault();

            //    return value;
            //}

        }
    }
}
