using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Web;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class CartController : Controller
    {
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

        public ActionResult Index()
        {
            ViewData["Title"] = "Giỏ Hàng";
            var model = GetCurrentCart();
            return View(model);
        }

        public ActionResult RemoveItem(int id)
        {
            var cart = GetCurrentCart();

            var itemsToRemove = cart.Items.Where(i => i.ProductId == id).ToList();

            if (itemsToRemove.Any())
            {
                foreach (var item in itemsToRemove)
                {
                    cart.Items.Remove(item);
                }
                TempData["SuccessMessage"] = $"Đã xóa sản phẩm khỏi giỏ hàng.";
                Session[CartSessionKey] = cart;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Checkout(CustomerInfo customerData)
        {
            var cart = GetCurrentCart();

            if (ModelState.IsValid)
            {
                if (cart.Items.Any())
                {
                    // TODO: Logic lưu đơn hàng vào DB

                    Session.Remove(CartSessionKey);

                    TempData["SuccessMessage"] = $"Cảm ơn {customerData.FullName}. Đơn hàng tổng cộng {cart.TotalAmount.ToString("N0")} VND đã được tiếp nhận!";
                    return RedirectToAction("OrderConfirmation", "Cart");
                }
                else
                {
                    ModelState.AddModelError("", "Giỏ hàng của bạn đang trống!");
                }
            }

            var model = GetCurrentCart();
            model.CustomerInfo = customerData;
            return View("Index", model);
        }

        public ActionResult OrderConfirmation()
        {
            ViewData["Title"] = "Đặt hàng thành công";
            return View();
        }

        [ChildActionOnly]
        public ActionResult CartSummary()
        {
            var cart = GetCurrentCart();
            int count = cart.Items.Sum(item => item.Quantity);
            return PartialView("_CartSummaryPartial", count);
        }
    }
}