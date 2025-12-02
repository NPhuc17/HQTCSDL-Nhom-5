using System.Web.Mvc;
using System.Linq;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ProductDataService _service = new ProductDataService();

        public ActionResult Index()
        {
            var allProducts = _service.GetProductsByBrand("Tất cả sản phẩm");

            var model = new HomeViewModel
            {
                FeaturedProducts = allProducts.Take(4).ToList(),
                DiscountProducts = allProducts.Where(p => p.BasePrice > 10000000).Take(4).ToList()
            };

            ViewData["Title"] = "Trang chủ";
            return View(model);
        }

        public ActionResult About()
        {
            ViewData["Title"] = "Giới thiệu Tech Mobile";
            return View();
        }
    }
}