using Microsoft.AspNetCore.Mvc;
using ProductWithSliderASPMVC.Data;

namespace ProductWithSliderASPMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
           
            
            return View();
        }
    }
}
