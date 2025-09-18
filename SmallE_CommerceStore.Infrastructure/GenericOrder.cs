using SmallE_CommerceStore.Application;
using SmallE_CommerceStore.DBContext.AddContext;
using SmallE_CommerceStore.Models;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallE_CommerceStore.Infrastructure
{
    public class OrderRepository:GenericRepoistory<Order,int>, IOrderRepository
    {
        public OrderRepository(SetDBContext dbContext):base(dbContext) { }
    }
}
