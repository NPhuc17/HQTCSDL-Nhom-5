using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class ProductDataService
    {
        private TechMobileDataContextDataContext db = new TechMobileDataContextDataContext();

        public List<Product> GetProductsByBrand(string brand)
        {
            IQueryable<Product> productsQuery = db.Products;

            if (!string.IsNullOrEmpty(brand) && brand != "Tất cả sản phẩm")
            {
                productsQuery = productsQuery.Where(p => p.Brand == brand);
            }

            return productsQuery.ToList();
        }

        //public ProductDetailViewModel GetProductDetail(int id)
        //{
        //    var linqProduct = db.Products.SingleOrDefault(p => p.ProductID == id);

        //    if (linqProduct == null) return null;

        //    var productVM = new ProductDetailViewModel
        //    {
        //        ProductId = linqProduct.ProductID,
        //        Name = linqProduct.Name,
        //        Brand = linqProduct.Brand,
        //        Rating = (double)(linqProduct.Rating ?? 0),
        //        ReviewCount = 128,
        //        DescriptionTitle = linqProduct.Name,
        //        DescriptionLead = linqProduct.Description,
        //        ImageUrl = product.ImageUrl,   // thêm dòng này


        //        AvailableVariants = linqProduct.ProductVariants.Select(v => new ProductVariant
        //        {
        //            Storage = v.Storage,
        //            Color = v.Color,
        //            Price = v.Price,
        //            OriginalPrice = v.OriginalPrice,
        //        }).ToList(),

        //        AvailableColors = linqProduct.ProductVariants
        //            .Select(v => v.Color)
        //            .Distinct()
        //            .Where(c => c != null)
        //            .Select(colorName => new ProductColor
        //            {
        //                ColorName = colorName,
        //                HexCode = "#333333",
        //                ImageUrls = new List<string> { "/Content/Images/default-product.jpg" }
        //            }).ToList(),

        //        Specifications = new Dictionary<string, string> { { "Màn hình", "Dữ liệu DB tạm thời" } },
        //        RelatedProducts = GetProductsByBrand(linqProduct.Brand).Where(p => p.ProductID != linqProduct.ProductID).Take(4).ToList()
        //    };

        //    return productVM;
        //}
        public ProductDetailViewModel GetProductDetail(int id)
        {
            var linqProduct = db.Products.SingleOrDefault(p => p.ProductID == id);

            if (linqProduct == null) return null;

            // Lấy tất cả hình ảnh từ ProductVariants theo màu
            var colorImages = linqProduct.ProductVariants
    .GroupBy(v => v.Color)
    .ToDictionary(
        g => g.Key,
        g => new List<string>
        {
            linqProduct.ImageUrl ?? "/Content/Images/default-product.jpg"
        }
    );


            var productVM = new ProductDetailViewModel
            {
                ProductId = linqProduct.ProductID,
                Name = linqProduct.Name,
                Brand = linqProduct.Brand,
                Rating = (double)(linqProduct.Rating ?? 0),
                ReviewCount = 128,

                // 🔥 Sửa đúng — lấy ảnh chính từ cột ImageUrl của Products
                ImageUrl = linqProduct.ImageUrl ?? "/Content/Images/default-product.jpg",

                DescriptionTitle = linqProduct.Name,
                DescriptionLead = linqProduct.Description,

                // Danh sách phiên bản (màu + dung lượng)
                AvailableVariants = linqProduct.ProductVariants.Select(v => new ProductVariant
                {
                    Storage = v.Storage,
                    Color = v.Color,
                    Price = v.Price,
                    OriginalPrice = v.OriginalPrice
                }).ToList(),

                // 🔥 Thêm ImageUrls cho từng màu
                AvailableColors = colorImages.Select(c => new ProductColor
                {
                    ColorName = c.Key,
                    HexCode = "#333333",
                    ImageUrls = c.Value
                }).ToList(),

                Specifications = new Dictionary<string, string>
        {
            { "Màn hình", "Dữ liệu DB tạm thời" }
        },

                // Sản phẩm liên quan
                RelatedProducts = GetProductsByBrand(linqProduct.Brand)
                                    .Where(p => p.ProductID != linqProduct.ProductID)
                                    .Take(4)
                                    .ToList()
            };

            return productVM;
        }

    }
}