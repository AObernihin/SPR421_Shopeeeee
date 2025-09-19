using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SPR421_Shop.Models;
using SPR421_Shop.Repositories.Categories;
using SPR421_Shop.Repositories.Product;
using SPR421_Shop.ViewModels;

namespace SPR421_Shop.Controllers
{
    //[Authorize(Roles = "admin")]
    public class CategoryController : Controller
    {
        private readonly ILogger<CategoryController> _logger;
  
        private readonly IProductRepository _productRepository;
        private readonly PaginationVM _pagination;
        private readonly ICategoryRepository _categoryRepository;

        public CategoryController(ILogger<CategoryController> logger,  ICategoryRepository categoryRepository, IOptions<PaginationVM> pagination)
        {
            _logger = logger;
            
            _categoryRepository = categoryRepository;
            _pagination = pagination.Value;
        }


        public IActionResult Index(string? category, int page = 1)
        {
            _pagination.Page = page;

            var categories = _categoryRepository.GetByPagination(_pagination);

            var viewModel = new CategoryVM
            {
                Category = category,
                Categories = _categoryRepository.Categories,
                Pagination = _pagination,
                
            };
            ViewBag.CurrentCategory = category;
            return View(viewModel);
        }

        // GET
        public IActionResult Create()
        {
            return View();
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken] // Захист від CSRF атак
        public IActionResult Create(CreateCategoryVM viewModel)
        {
            if(!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var res = _categoryRepository.IsExists(viewModel.Name!);
            if (res)
            {
                ModelState.AddModelError("Name", $"Категорія \"{viewModel.Name}\" вже існує");
                return View(viewModel);
            }

            var model = new Category
            {
                Name = viewModel.Name!
            };

            _categoryRepository.Create(model);
            return RedirectToAction("Index");
        }

        // GET
        public IActionResult Update(int id)
        {
            var model = _categoryRepository.GetById(id);
            if(model == null)
            {
                return RedirectToAction("Index");
            }

            var viewModel = new UpdateCategoryVM
            {
                Id = model.Id,
                Name = model.Name
            };
            
            return View(viewModel);
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken] // Захист від CSRF атак
        public IActionResult Update(UpdateCategoryVM viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var res = _categoryRepository.IsExists(viewModel.Name!);
            if (res)
            {
                ModelState.AddModelError("Name", $"Категорія \"{viewModel.Name}\" вже існує");
                return View(viewModel);
            }

            var model = new Category
            {
                Id = viewModel.Id,
                Name = viewModel.Name!
            };

            _categoryRepository.Update(model);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var category = _categoryRepository.GetById(id);

            if (category != null)
            {
                _categoryRepository.Delete(category);
            }
            
            return RedirectToAction("Index");
        }
    }
}