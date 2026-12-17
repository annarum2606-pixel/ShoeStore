using ShoeStoreLibrary.Models;

namespace ShoeStoreLibrary
{
    public class ProductCard
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Composition { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string StockText { get; set; } = string.Empty;
        public string PriceText { get; set; } = string.Empty;
        public decimal FinalPriceValue { get; set; }
        public string RawCategory { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public string BackgroundColor { get; set; } = "#FFFFFF";

        public ProductCard(Product product, bool hasOrdersLastMonth)
        {
            Id = product.Id;
            Title = product.Production + " | " + product.Name;
            Category = "Категория: " + product.Category;
            RawCategory = product.Category ?? "";
            Composition = "Состав: " + product.Compound;
            Description = product.Description ?? "Описание отсутствует";

            int totalAmount = product.StockItems.Sum(s => s.Amount);

            StockText = totalAmount > 5 ? "Количество: много" : "Количество: мало";
            BackgroundColor = totalAmount <= 3 ? "#FF8080" : "#FFFFFF";

            decimal finalPrice = hasOrdersLastMonth ? product.Price : product.Price * 0.75m;
            FinalPriceValue = finalPrice;
            PriceText = finalPrice.ToString("0.00") + " руб.";

            string path1 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", product.Image ?? "");
            string path2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", product.Image ?? "");

            if (!string.IsNullOrEmpty(product.Image) && File.Exists(path1))
                ImagePath = path1;
            else if (!string.IsNullOrEmpty(product.Image) && File.Exists(path2))
                ImagePath = path2;
            else
                ImagePath = "/Resources/picture.png";
        }
    }
}