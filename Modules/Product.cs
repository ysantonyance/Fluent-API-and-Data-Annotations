using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ProjectPractice_.NET.Modules
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "You must have Product name")]
        [StringLength(50, MinimumLength = 2)]
        public string? Name { get; set; }

        [Range(1, 100)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public ICollection<Review>? Reviews { get; set; }

        public Product() 
        {
            Name = "Product";
            Price = 10;
        }

        public Product(string? name, decimal price)
        {
            Name = name;
            Price = price;
        }
    }
}
