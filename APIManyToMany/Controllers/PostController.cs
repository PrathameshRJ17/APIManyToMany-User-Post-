using APIManytoManysln.Domain;
using ManytoMany.Infrastructure;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIManyToMany.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly PostService _PostServ;
        public PostController(PostService PostServ)
        {
            _PostServ = PostServ;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var posts = await _PostServ.GetAllPost();
            return Ok(posts);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            return Ok(await _PostServ.GetPostById(id));

        }

        [HttpPost]
        public async Task<IActionResult> PostUser(Post entity)
        {
            return Ok(await _PostServ.AddPost(entity));

        }

        [HttpPut]
        public async Task<IActionResult> Update(int id, Post entity)
        {
            await _PostServ.UpdatePost(id, entity);
            return Ok(await _PostServ.GetPostById(id));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingdata = await _PostServ.GetPostById(id);
            await _PostServ.DeletePost(id);
            return NoContent();
        }

        [HttpPost("addpost/{username}")]
        public async Task<IActionResult> AddPostWithUser(Post post, string username )
        {
            var result = await _PostServ.Addpostwithuser(post, username);
            return Ok(result);
        }

    }
}
