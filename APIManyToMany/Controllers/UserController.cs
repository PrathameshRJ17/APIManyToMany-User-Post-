using APIManytoManysln.Domain;
using ManytoMany.Infrastructure;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIManyToMany.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService _serve;
        public UserController(UserService serve)
        {
            _serve = serve;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var Users = await _serve.GetAllUser();
            return Ok(Users);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            return Ok(await _serve.GetUserById(id));

        }

        [HttpPost]
        public async Task<IActionResult> PostUser(User entity)
        {
            return Ok(await _serve.AddUser(entity));

        }

        [HttpPut]
        public async Task<IActionResult> Update(int id,User entity)
        {
            await _serve.UpdateUser(id, entity);
            return Ok(await _serve.GetUserById(id));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingdata = await _serve.GetUserById(id);
            var name = existingdata.UserName;
            await _serve.DeleteUser(id);
            return Ok(new {message=$"{name} deleted successfully"});
        }

        [HttpPost("addpost/{username}")]
        public async Task<IActionResult> AddPostWithUser(User user, string username)
        {
            var result = await _serve.Addpostwithuser(user, username);
            return Ok(result);
        }
    }
}

