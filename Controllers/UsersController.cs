using ApiJwt.Models.Entities;
using ApiJwt.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiJwt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUsersServices _context ;

        public UsersController(IUsersServices context)=> _context = context;

        
        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            var users = await _context.GetAllAsync();
            return Ok(users);
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            var users = await _context.GetUsersById(id);
            return Ok(users);
        }

        
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Users user)
        {
            var created = await _context.CreateUsersAsync(user);
            return CreatedAtAction(nameof(GetById),new { id = created.Id}, created);
        }

        
        [HttpPut]
        public async Task<ActionResult> Update([FromBody] Users users)
        {
            var updated = await _context.UpdateUsersAsync(users);
            return Ok(updated);
        }

        
        [HttpDelete("{id}")]
        public async Task<ActionResult> Deleted(int id)
        {
            var deleted = await _context.DeleteUsersAsyn(id);
            return Ok(deleted);
        }
    }
}