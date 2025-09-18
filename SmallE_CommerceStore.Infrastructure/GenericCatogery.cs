using SmallE_CommerceStore.Application;
using SmallE_CommerceStore.DBContext.AddContext;
using SmallE_CommerceStore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallE_CommerceStore.Infrastructure
{
    public class CategoryRepository : GenericRepoistory<Catogery, int>, ICatogeryRepository
    {
        public CategoryRepository(SetDBContext context) : base(context)
        {
        }
    }
}
