using LogicLayer.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Interfaces
{
    public interface IUserDAL
    {
        public bool addUser(User user);
        public bool removeUser(int userID);
        public bool updateUser(User user);
        public List<User> GetAllUsers();
        public User GetUser(int userID);
    }
}
