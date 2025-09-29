using APIManytoMany.Application;
using APIManytoManysln.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManytoMany.Infrastructure
{
    public class PostService
    {
        private readonly IUserPost<Post,int> _userPost;
        
        public PostService(IUserPost<Post, int> userPost)
        {
            _userPost = userPost;
        }

        public async Task<IEnumerable<Post>> GetAllPost()
        {
            return await _userPost.gettAll();
        }

        public async Task<Post> GetPostById(int id)
        {
            return await _userPost.GetById(id);
        }

        public async Task<Post> AddPost(Post entity)
        {
            return await _userPost.Add(entity);
        }

        public async Task UpdatePost(int id, Post entity)
        {
            await _userPost.update(id, entity);

        }

        public async Task DeletePost(int id)
        {
            await _userPost.Delete(id);
        }

        public async Task<Post> Addpostwithuser(Post post, string username)
        {
            return await _userPost.Addpostwithuser(post, username);
        }
    }
}
