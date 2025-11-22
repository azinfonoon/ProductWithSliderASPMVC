using ProductWithSliderASPMVC.Models.Dtos;

namespace ProductWithSliderASPMVC.Models.ViewModel
{
    public class ProductIndexViewModel
    {
        public List<ProductSliderDto> Sliders { get; set; } = new List<ProductSliderDto>();

        public List<ProductFeatureDto> FeaturProduct { get; set; } = new List<ProductFeatureDto>();
    }
}
