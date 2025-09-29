using APIManytoMany.Application;
using APIManytoManysln.Domain;
using ManytoManysln.Data;
using Microsoft.EntityFrameworkCore;

namespace ManytoMany.Infrastructure
{

    //interface - repository - service - controller
    public class UserRepository : IUserPost<User, int>
    {
        private readonly UserPostContext _context;

        public  UserRepository(UserPostContext context)
        {
            _context = context;
        } 


        public async Task<IEnumerable<User>> gettAll()
        {
            return await _context.users.Include(u=>u.UserPosts).ThenInclude(u=>u.Posts).ToListAsync();

        }

        public async Task<User> GetById(int id)
        {
            return await _context.users.FirstOrDefaultAsync(u => u.UserId == id) ?? throw new Exception("user not found ");
        }

        public async Task<User> Add(User entity)
        {
            await _context.users.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task update(int id, User entity)
        {
            _context.users.Update(entity);
            await _context.SaveChangesAsync();

        }

        public async Task Delete(int id)
        {
            var User = await _context.users.FindAsync(id);
             _context.users.Remove(User);
            await _context.SaveChangesAsync();
        }

        public async Task<User> Addpostwithuser(User entity, string username)
        {
            var user = await _context.users
                .FirstOrDefaultAsync(u => u.UserName == username);

            if (user == null)
            {
                throw new KeyNotFoundException($"User with username '{username}' not found");
            }

            var userPost = new UserPost
            {
                UserId = user.UserId,
                PostId = entity.UserId,
                IsAuthor = true
            };

            _context.users.Update(user);
            await _context.SaveChangesAsync();

            return user;
        }

    }
}

