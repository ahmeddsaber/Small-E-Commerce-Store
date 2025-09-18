using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallE_CommerceStore.Models
{
    public class Product: BaseEntity<int>
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public int Stock { get; set; }

        public decimal Price { get; set; }

        public string? Image { get; set; }
        public int CategoryId { get; set; }
        public Catogery catogery { get; set; } = new Catogery();

        public ICollection<OrderItem> orderItems { get; set; } = new List<OrderItem>();

    }
}
