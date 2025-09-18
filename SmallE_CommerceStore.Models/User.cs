using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallE_CommerceStore.Models
{
    public class User : BaseEntity<int>
    {
        public string Name { get; set; } = null!;
        public string password { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Role { get; set; } = "User";
        public int OrderId { get; set; }
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
