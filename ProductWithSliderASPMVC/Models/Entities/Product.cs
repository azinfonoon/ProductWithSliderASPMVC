namespace ProductWithSliderASPMVC.Models.Entities
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public double DiscountPercentage { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Category { get; set; }
        public double Rating { get; set; }
        public string PhotoUrl { get; set; }
        public bool IsSlider { get; set; }
        public bool IsFeature { get; set; }
        public int Quantity { get; set; }

    }
}
