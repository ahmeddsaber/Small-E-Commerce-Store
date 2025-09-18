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
    internal class UserRepository:GenericRepoistory<User, int>,IUserRepositoy
    {
        public UserRepository(SetDBContext setDBContext):base(setDBContext) { }
    }
}
