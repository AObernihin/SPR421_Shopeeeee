using SPR421_Shop.Models;

namespace SPR421_Shop.ViewModels
{
    public class CategoryVM
    {
        public PaginationVM Pagination { get; set; } = new();
        public IEnumerable<Category> Categories { get; set; } = [];

        public string? Category { get; set; } = null;
    }
}
