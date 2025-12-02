using System.Collections.Generic;

namespace WebApplication1.Models
{
    public class ProductColor
    {
        public string ColorName { get; set; }
        public string HexCode { get; set; }
        public List<string> ImageUrls { get; set; }
    }

    public class ProductDetailViewModel
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Brand { get; set; }
        public double Rating { get; set; }
        public int ReviewCount { get; set; }

        public List<ProductColor> AvailableColors { get; set; }
        public List<ProductVariant> AvailableVariants { get; set; }

        public Dictionary<string, string> Specifications { get; set; }
        public string DescriptionTitle { get; set; }
        public string DescriptionLead { get; set; }
        public List<string> Highlights { get; set; }
        public string ImageUrl { get; set; }


        public List<Product> RelatedProducts { get; set; } = new List<Product>();
    }
}