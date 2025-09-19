using SPR421_Shop.Models;
using SPR421_Shop.ViewModels;

namespace SPR421_Shop.Repositories.Categories
{
    public interface ICategoryRepository
    {
        IQueryable<Category> Categories { get; }
        void Create(Category model);
        void Update(Category model);
        void Delete(Category model);
        Category? GetById(int id);
        Category? GetByName(string name);
        bool IsExists(string name);
        IQueryable<Models.Category> SetPagination(IQueryable<Models.Category> categories, PaginationVM pagination);
        IQueryable<Models.Category> GetByPagination(PaginationVM pagination);


    }
}
