namespace webtest.Models
{
    public class SanPhamModel
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }

        public SanPhamModel() { }

        public SanPhamModel(string name, decimal price, string imageUrl)
        {
            Name = name;
            Price = price;
            ImageUrl = imageUrl;
        }
    }
}
