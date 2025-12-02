using System.Linq;
using System.Web.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductDataService _service = new ProductDataService();
        private const string CartSessionKey = "CartItems";

        private CartViewModel GetCurrentCart()
        {
            var cart = Session[CartSessionKey] as CartViewModel;

            if (cart == null)
            {
                cart = new CartViewModel();
                Session[CartSessionKey] = cart;
            }

            return cart;
        }

        public ActionResult List(string brand = "Tất cả sản phẩm")
        {
            var products = _service.GetProductsByBrand(brand);

            var model = new ProductListViewModel
            {
                PageTitle = brand,
                Products = products
            };

            ViewData["Title"] = model.PageTitle;
            return View(model);
        }

        public ActionResult Details(int id)
        {
            var productVM = _service.GetProductDetail(id);

            if (productVM == null)
            {
                return HttpNotFound();
            }

            ViewData["Title"] = productVM.Name;
            return View(productVM);
        }

        [HttpPost]
        public ActionResult AddToCart(int productId, string color, string storage, int quantity)
        {
            var cart = GetCurrentCart();
            var productDetail = _service.GetProductDetail(productId);

            if (productDetail == null)
                return RedirectToAction("Index", "Cart");

            var variant = productDetail.AvailableVariants
                .FirstOrDefault(v => v.Color == color && v.Storage == storage);

            if (variant == null)
                return RedirectToAction("Index", "Cart");

            // 👉 Tạo KEY duy nhất cho variant trong giỏ hàng
            string cartKey = $"{productId}-{storage}-{color}";

            var existingItem = cart.Items
                .FirstOrDefault(i => i.CartKey == cartKey);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    ProductId = productId,
                    ProductName = $"{productDetail.Name} ({storage}, {color})",
                    CartKey = cartKey,
                    Price = variant.Price,
                    Quantity = quantity
                });
            }

            Session[CartSessionKey] = cart;

            TempData["SuccessMessage"] =
                $"Đã thêm {quantity} sản phẩm {productDetail.Name} vào giỏ hàng!";

            return RedirectToAction("Index", "Cart");
        }
    }
}
