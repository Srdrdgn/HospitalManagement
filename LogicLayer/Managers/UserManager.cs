using LogicLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Managers
{
    public class UserManager
    {
        IUserDAL _usermanager;
        public UserManager(UserManager userManager) 
        {
            userManager = _usermanager;
        }
    }
}
