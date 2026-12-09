using Carbook.Persistence.Context;
using CarBook.Application.Interfaces.CommentInterfaces;
using CarBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Carbook.Persistence.Repositories.CommentRepositories
{
    public class CommentRepository : ICommentRepository
    {
        private readonly CarbookContext _context;
        public CommentRepository(CarbookContext context)
        {
            _context = context;
        }
        public List<Comment> GetCommentListByBlogId(int id)
        {
            var values = _context.Comments.Where(x => x.BlogId == id).Include(x => x.Blog).ThenInclude(x => x.Author).ToList();
            return values;
            //  var values = _context.Comments
            //    .AsNoTracking() // Performans için takip edilmez
            //    .Where(x => x.BlogId == id)
            //     .OrderByDescending(x => x.CreatedDate) // En yeni yorumlar en üstte
            //     .ToList();

            // return values;

            //dto kullanılırsa
            //      var values = _context.Comments
            //.AsNoTracking()
            //.Where(x => x.BlogId == id)
            //.OrderByDescending(x => x.CreatedDate)
            //.Select(x => new CommentDto
            //{
            //    CommentText = x.Text,
            //    AuthorName = x.Author.Name, // Sadece yazar adı çekiliyor
            //    CreatedDate = x.CreatedDate
            //})
            //.ToList();

            //      return values;
        }
        public List<Comment> GetCommentListWithAllInfo()
        {
            //var values = _context.Comments.Include(x => x.Blog).ThenInclude(x => x.Author).ToList();
            //return values;
            var values = _context.Comments
    .AsNoTracking() // Performans için takip edilmez
    .Include(x => x.Blog) // Eğer Blog bilgisi gerekiyorsa
    .ThenInclude(x => x.Author) // Eğer Author bilgisi gerekiyorsa
    .OrderByDescending(x => x.CreatedDate) // En yeni yorumlar en üstte
    .ToList();

            return values;
        }
    }
}
