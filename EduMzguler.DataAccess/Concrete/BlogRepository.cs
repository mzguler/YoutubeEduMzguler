using EduMzguler.DataAccess.Abstract;
using EduMzguler.DataAccess.Context;
using EduMzguler.DataAccess.Repositories;
using EduMzguler.Entity.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EduMzguler.DataAccess.Concrete
{
    public class BlogRepository : GenericRepository<Blog>, IBlogRepository
    {
        private readonly OnlineMzgulerEdu _educontext;
        public BlogRepository(OnlineMzgulerEdu _context) : base(_context)
        {
            _educontext = _context;
        }

        List<Blog> IBlogRepository.GetBlogsWithCategories()
        {
            return _educontext.Blogs.Include(x=>x.BlogCategory).ToList();
        }
    }
}
