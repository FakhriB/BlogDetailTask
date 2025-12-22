using Fiorello.Data;
using Fiorello.Models;
using Fiorello.Services.Interfaces;
using Fiorello.ViewModels.Blog;
using Microsoft.EntityFrameworkCore;

namespace Fiorello.Services
{
    public class BlogService : IBlogService
    {
        private readonly AppDbContext _context;
        public BlogService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<BlogUIVM>> GetAllAsync()
        {
            IEnumerable<BlogUIVM> blogs = await _context.Blogs.
                Include(b => b.BlogImages).
                Select(b => new BlogUIVM
                {
                    Id = b.Id,
                    Title = b.Title,
                    CreatedDate = b.CreatedDate,
                    Description = b.Description,
                    Image = b.BlogImages.FirstOrDefault(i => i.IsMain).Image

                })
                . ToListAsync();
            return blogs;
        }
    }
}
