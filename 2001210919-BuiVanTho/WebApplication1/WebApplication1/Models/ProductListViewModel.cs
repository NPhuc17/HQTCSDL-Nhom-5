using System.Collections.Generic;

namespace WebApplication1.Models
{
    public class ProductListViewModel
    {
        public string PageTitle { get; set; }
        public List<Product> Products { get; set; } = new List<Product>();
    }
}