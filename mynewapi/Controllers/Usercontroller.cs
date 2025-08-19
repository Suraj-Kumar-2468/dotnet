using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using mynewapi.Services;
using mynewapi.Models;

namespace mynewapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly MongoDBService _mongoDBService;

        public UserController(MongoDBService mongoDBService)
        {
            _mongoDBService = mongoDBService;
        }

        // GET api/user
        [HttpGet]
        public async Task<ActionResult<List<User>>> Get()
        {
            var users = await _mongoDBService.GetAsync();
            return Ok(users);
        }

        // ✅ GET api/user/{id} — needed for CreatedAtAction
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetById([FromRoute] string id)
        {
            var user = await _mongoDBService.GetAsyncById(id);
            if (user is null) return NotFound();
            return Ok(user);
        }

        // POST api/user
        [HttpPost]
        public async Task<ActionResult> PostData([FromBody] User user)
        {
            await _mongoDBService.CreateAsync(user);

            // ✅ Point to the single-item GET so ASP.NET can build Location header
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }

        // DELETE api/user/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] string id)
        {
            await _mongoDBService.DeleteAsync(id);
            return NoContent();
        }
    }
}