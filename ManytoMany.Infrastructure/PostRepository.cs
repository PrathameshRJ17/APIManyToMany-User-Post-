using APIManytoMany.Application;
using APIManytoManysln.Domain;
using ManytoManysln.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManytoMany.Infrastructure
{
    public class PostRepository : IUserPost<Post,int>

    {
        private readonly UserPostContext _context;

        public PostRepository(UserPostContext context)
        {
            _context = context;
        }

        public async Task<Post> Add(Post entity)
        {
            await _context.posts.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task Delete(int id)
        {
            var Post = await _context.posts.FindAsync(id);
            _context.posts.Remove(Post);
            await _context.SaveChangesAsync();
        }

        public async  Task<Post> GetById(int id)
        {
            return await _context.posts.FirstOrDefaultAsync(u => u.PostId == id) ?? throw new Exception("user not found ");
        }

        public async Task<IEnumerable<Post>> gettAll()
        {
            return await _context.posts.Include(u => u.UserPosts).ThenInclude(u => u.Users).ToListAsync();
        }

        public async Task update(int id, Post entity)
        {
            _context.posts.Update(entity);
            await _context.SaveChangesAsync();

        }

        public async Task<Post> Addpostwithuser(Post post, string username)
        {
            User user = await _context.users.FirstOrDefaultAsync(u => u.UserName == username) ?? throw new KeyNotFoundException("Username doesnot exist");
            UserPost up = new UserPost()
            {
                UserId = user.UserId,
                PostId = post.PostId,
                IsAuthor = true
            };
            _context.posts.Add(post);
            _context.SaveChanges();
            return post;
        }
        

    }
}
