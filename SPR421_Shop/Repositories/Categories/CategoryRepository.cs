using Microsoft.EntityFrameworkCore;
using SPR421_Shop.Models;
using SPR421_Shop.ViewModels;

namespace SPR421_Shop.Repositories.Categories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<Category> Categories => _context.Categories;

        public void Create(Category model)
        {
            _context.Categories.Add(model);
            _context.SaveChanges();
        }

        public void Delete(Category model)
        {
            _context.Categories.Remove(model);
            _context.SaveChanges();
        }

        public Category? GetById(int id)
        {
            return _context.Categories
                .FirstOrDefault(c => c.Id == id);
        }

        public Category? GetByName(string name)
        {
            return _context.Categories
                .FirstOrDefault(c => c.Name.ToLower() == name.ToLower());
        }

        public bool IsExists(string name)
        {
            return _context.Categories
                .Any(c => c.Name.ToLower() == name.ToLower());
        }

        public void Update(Category model)
        {
            _context.Categories.Update(model);
            _context.SaveChanges();
        }
        public IQueryable<Category> SetPagination(IQueryable<Category> categories, PaginationVM pagination)
        {
            pagination.TotalCount = categories.Count();
            pagination.PageCount = (int)Math.Ceiling((double)pagination.TotalCount / pagination.PageSize);

            int page = pagination.Page < 1 ? 1 : pagination.Page;
            if (page > pagination.PageCount) page = pagination.PageCount;
            pagination.Page = page;

            int skip = (page - 1) * pagination.PageSize;
            return categories.Skip(skip).Take(pagination.PageSize);
        }

        public IQueryable<Category> GetByPagination(PaginationVM pagination)
        {
            return SetPagination(_context.Categories, pagination);
        }


      

        
    }
}
