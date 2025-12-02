using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class CustomerInfo
    {
        [Required(ErrorMessage = "Vui lòng nhập Họ và tên.")]
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Email.")]
        [EmailAddress(ErrorMessage = "Địa chỉ Email không hợp lệ.")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Số điện thoại.")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn Tỉnh/Thành.")]
        [Display(Name = "Tỉnh/Thành")]
        public string State { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập Địa chỉ.")]
        [Display(Name = "Địa chỉ")]
        public string Address { get; set; }
    }

    //public class CartItem
    //{
    //    public int ProductId { get; set; }
    //    public string ProductName { get; set; }
    //    public decimal Price { get; set; }
    //    public int Quantity { get; set; }
    //    public decimal Subtotal => Price * Quantity;
    //}

    public class CartViewModel
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        public decimal TotalAmount => Items.Sum(i => i.Subtotal);
        public CustomerInfo CustomerInfo { get; set; } = new CustomerInfo();
    }
}