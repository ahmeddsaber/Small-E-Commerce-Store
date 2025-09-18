using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallE_CommerceStore.Models
{
    public class Catogery:BaseEntity<int>
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public int ProductId { get; set; }
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
