using APIManytoMany.Application;
using APIManytoManysln.Domain;
using Azure.Core;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManytoMany.Infrastructure
{
    public class UserService 
    {
        //here repository function
        private readonly IUserPost<User, int> _usrrepo;

        public UserService(IUserPost<User, int> usrrepo)
        {
            _usrrepo = usrrepo;
        }

        public async Task<IEnumerable<User>> GetAllUser()
        {
            return await _usrrepo.gettAll();
        }

        public async Task<User> GetUserById(int id)
        {
            return await _usrrepo.GetById(id);
        }

        public async Task<User> AddUser(User entity)
        {
            return await _usrrepo.Add(entity);
        }

        public async Task UpdateUser(int id, User entity)
        {
            await _usrrepo.update(id,entity);

        }

        public async Task DeleteUser(int id)
        {
            await _usrrepo.Delete(id);
        }

        public async Task<User> Addpostwithuser(User user,string Username)
        {
            return await _usrrepo.Addpostwithuser(user, Username);
        }

    }
}
