using Carbook.Persistence.Context;
using CarBook.Application.Interfaces.TagBlogInterfaces;
using CarBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Carbook.Persistence.Repositories.TagBlogRepositories
{
    public class TagBlogRepository : ITagBlogRepository
    {
        private readonly CarbookContext _context;
        public TagBlogRepository(CarbookContext context)
        {
            _context = context;
        }
        public List<TagBlog> GetBlogListByTagId(int id)
        {
            var values = _context.TagBlogs.Where(x => x.Tag.TagId == id).Include(x => x.Blog).ThenInclude(x => x.Author).Include(x => x.Tag).Include(x => x.Blog).ThenInclude(x => x.Category).Include(x => x.Blog.Comments.OrderByDescending(c => c.CreatedDate).Take(5)).ToList();
            return values;
        }
        public List<TagBlog> GetTagBlogByBlogId(int id)
        {
            var values = _context.TagBlogs.Where(x => x.BlogId == id).Include(x => x.Blog).Include(x => x.Tag).ToList();
            return values;
        }
    }
}
