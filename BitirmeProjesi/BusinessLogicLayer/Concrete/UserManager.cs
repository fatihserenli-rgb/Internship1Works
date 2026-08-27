using DataAccessLayer.Entity;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Teknoroma.Business.Concrete
{
    public class UserManager
    {
        private readonly Repository<User> Repository = new Repository<User>();

        public UserManager() {}

        public User Login(string username, string password)
        {
            
            var user = Repository.Get(filter: u => u.Username == username && u.PasswordHash == password && u.IsActive,
                include: query => query.Include(x => x.Role).ThenInclude(r => r.RolePermissions).ThenInclude(rp => rp.Permission));

            if (user == null) throw new Exception("Kullanıcı adı veya şifre geçersiz."); ;

            return user;
        }

        public List<User> GetAllUsers()
        {
            return Repository.GetAll(x => x.IsActive).ToList();
        }

        public void AddUser(User user)
        {
            var existingUser = Repository.Get(x => x.Username == user.Username);
            if (existingUser != null)
            {
                if (existingUser.IsActive) {
                    throw new Exception("Bu kullanıcı adı zaten sistemde kayıtlı. Lütfen farklı bir kullanıcı adı seçin.");
                }
                existingUser.IsActive = true;
            }

            Repository.Add(user);
        }

        public User GetUserById(int id)
        {
            return Repository.Get(x => x.Id == id);
        }

        public void UpdateUser(User user)
        {
            Repository.Update(user);
        }
    }
}