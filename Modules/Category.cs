using Azure;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProjectPractice_.NET.Modules
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "You must have Category name")]
        [StringLength(50, MinimumLength = 2)]
        public string? Name { get; set; }
        public ICollection<Product>? Products { get; set; }


        public Category()
        {
            Name = "Unknown";
        }

        public Category(string? name)
        {
            Name = name;
        }
    }
}
