using CarBook.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Interfaces.CategoryInterfaces
{
    public interface ICategoryRepository
    {
        public List<Category> GetCategoryListWithBlogCount();
        List<Blog> GetBlogListByCategoryId(int categoryid);
    }
}
