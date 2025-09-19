using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SPR421_Shop.Models;
using SPR421_Shop.Repositories.Product;
using SPR421_Shop.ViewModels;

namespace SPR421_Shop.Controllers
{
    //[Authorize(Roles = "admin")]
    public class ProductController : Controller

    {
        private readonly ILogger<ProductController> _logger;
        private readonly AppDbContext _context;
        private readonly IProductRepository _productRepository;
        private readonly PaginationVM _pagination;
        
        private readonly IWebHostEnvironment _environment;

        public ProductController(ILogger<ProductController> logger, AppDbContext context, IProductRepository productRepository, IOptions<PaginationVM> pagination)
        {
            _logger = logger;
            _context = context;
            _productRepository = productRepository;
            _pagination = pagination.Value;
        }

        private string? SaveImage(IFormFile image)
        {
            try
            {
                var types = image.ContentType.Split('/');

                if (types.Length != 2 || types[0] != "image")
                {
                    return null;
                }

                string imageName = $"{Guid.NewGuid().ToString()}.{types[1]}";
                string rootPath = _environment.WebRootPath;
                string imagePath = Path.Combine(rootPath, "images", imageName);

                using (var fileStream = System.IO.File.Create(imagePath))
                {
                    using (var imageStream = image.OpenReadStream())
                    {
                        imageStream.CopyTo(fileStream);
                    }
                }

                return imageName;
            }
            catch (Exception)
            {
                return null;
            }
        }

       
             public IActionResult Index(string? category, int page = 1)
        {
            _pagination.Page = page;

            var products = !string.IsNullOrEmpty(category)
                ? _productRepository.GetByCategory(category, _pagination)
                : _productRepository.GetByPagination(_pagination);

            var viewModel = new HomeVM
            {
                Products = products,
                Categories = _context.Categories,
                Pagination = _pagination,
                Category = category
            };
            return View(viewModel);
        }
        
            
        

        public IActionResult Create()
        {
            var viewModel = new CreateProductVM
            {
                Categories = _context.Categories
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm] CreateProductVM viewModel)
        {
            var model = new Product
            {
                Name = viewModel.Name!,
                Description = viewModel.Description,
                CategoryId = viewModel.CategoryId,
                Amount = viewModel.Amount,
                Price = viewModel.Price
            };

            if (viewModel.Image != null)
            {
                model.Image = SaveImage(viewModel.Image);
            }

            _context.Products.Add(model);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}