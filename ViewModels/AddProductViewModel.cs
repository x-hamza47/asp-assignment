using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace crud_practice.ViewModels
{
    public class AddProductViewModel
    {
        [Required(ErrorMessage = "Product name is required!")]
        public string ProductName { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public string Quality { get; set; }
        [Required]
        public int Quantity { get; set; }
    }
}
