using EcommerceWebsite.Models;

namespace EcommerceWebsite.ViewModels
{
    public class HomeViewModel
    {
        public List<Product> HomeProducts { get; set; } = new();
        public List<Product> ElectronicsProducts { get; set; } = new();
    }
}
