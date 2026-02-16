using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ProjectPractice_.NET.Modules
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string ProductName { get; set; } = null!;

        [Range(1, 100)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        [Required]
        public int UserId { get; set; }       
        public User User { get; set; } = null!;    

        public Order()
        {
            ProductName = "Order";
            Price = 10;
        }

        public Order(string productName, decimal price)
        {
            ProductName= productName;
            Price = price;
        }

        public Order(string productName, decimal price, DateTime orderDate)
        {
            ProductName = productName;
            Price = price;
            OrderDate = orderDate;
        }

        public Order(string productName, decimal price, DateTime orderDate, int userId, User user)
        {
            ProductName = productName;
            Price = price;
            OrderDate = orderDate;
            UserId = userId;
            User = user;
        }
    }
}
