namespace ProductWithSliderASPMVC.Models.Dtos
{
    public class ProductFeatureDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double Price { get; set; }
        public double Rating { get; set; }
        public string PhotoUrl { get; set; }

    }
}
