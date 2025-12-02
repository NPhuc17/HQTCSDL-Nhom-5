using System.Collections.Generic;

namespace WebApplication1.Models
{
    public partial class Product { }

    public class HomeViewModel
    {
        public List<Product> FeaturedProducts { get; set; } = new List<Product>();
        public List<Product> DiscountProducts { get; set; } = new List<Product>();
    }
}