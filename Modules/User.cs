using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProjectPractice_.NET.Modules
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "You must have User name")]
        [StringLength(50, MinimumLength = 2)]
        public string? Name { get; set; }

        [Range(1, 120)]
        public int Age { get; set; }

        
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        [StringLength(50)]
        public string Address { get; set; } = "Ukraine";

        public ICollection<Order>? Orders { get; set; }
        public ICollection<Review>? Reviews { get; set; }

        public User()
        {
            Name = "Alex";
            Age = 25;
        }

        public User(string? name, int age)
        {
            Name = name;
            Age = age;
        }
    }
}
