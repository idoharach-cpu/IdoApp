using IdoApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IdoApp.Service
{
    public class DBMokup
    {
        private List<AppUser> _users = new List<AppUser>();
        public DBMokup()
        {
            _users.Add(new AppUser { UserEmail = "admin@mail.com", UserPassword = "123456", IsAdmin=true });
            _users.Add(new AppUser { UserEmail = "user1@mail.com", UserPassword = "123456" });
            _users.Add(new AppUser { UserEmail = "user2@mail.com", UserPassword = "123456" });
        }

        public AppUser GetUserByEmail(string uEmail)
        {
            return _users.Find(u => u.UserEmail == uEmail) ?? null;
        }
        public bool IsExist(string uEmail, string uPass)
        {
            return _users.Any(u => u.UserEmail == uEmail && u.UserPassword == uPass);
        }
        public void AddUser(AppUser newUser)
        {
            _users.Add(newUser);
        }

        //public bool IsExist(string uEmail, string uPass)
        //{
        //    return _users.Any(u => u.UserEmail == uEmail && u.UserPassword == uPass);
        //}
    }
}
