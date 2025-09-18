using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallE_CommerceStore.Models
{
     public class Order:BaseEntity<int>
    {
        public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Now);
        public string Status { get; set; } = "Panding";
        public int UserId { get; set; }
        public User User { get; set; } = null!;



        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();


    }
}
