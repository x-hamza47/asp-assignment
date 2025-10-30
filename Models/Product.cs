using Microsoft.EntityFrameworkCore;

namespace crud_practice.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string ProductName { get; set; }

        [Precision(8,2)]
        public decimal Price { get; set; }
        public string Quality { get; set; }

        public int Quantity { get; set; }
    }
}
