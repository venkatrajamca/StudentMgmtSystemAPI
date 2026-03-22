using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.API.Database;
using StudentManagementSystem.API.Model;

namespace StudentManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserDbContext oUserDbContext;
        public UsersController(UserDbContext poUserDbContext)
        {
            this.oUserDbContext = poUserDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var oUsers = await oUserDbContext.Users.ToListAsync();
            return Ok(oUsers);
        }
        [HttpPost]
        public async Task<IActionResult> AddUser([FromBody] Users poUsers)
        {
            await oUserDbContext.Users.AddAsync(poUsers);
            await oUserDbContext.SaveChangesAsync();
            return Ok(poUsers);
        }
        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> UpdateUser([FromRoute] int id, [FromBody] Users poUsers)
        {
            var oUsers = await oUserDbContext.Users.FirstOrDefaultAsync(a => a.UserId == id);
            if (oUsers == null)
            {
                return NotFound("User Not Found.");
            }
            oUsers.Name = poUsers.Name;
            oUsers.Email = poUsers.Email;
            oUsers.Password = poUsers.Password;
            oUsers.RoleId = poUsers.RoleId;
            oUsers.CountryId = poUsers.CountryId;
            oUsers.StateId = poUsers.StateId;
            oUsers.CityId = poUsers.CityId;
            oUsers.Status = poUsers.Status;
            await oUserDbContext.SaveChangesAsync();
            return Ok(poUsers);
        }
        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> DeleteUser([FromRoute] int id)
        {
            var oUsers = await oUserDbContext.Users.FirstOrDefaultAsync(a => a.UserId == id);
            if (oUsers == null)
            {
                return NotFound("User Not Found.");
            }
            oUserDbContext.Users.Remove(oUsers);
            await oUserDbContext.SaveChangesAsync();
            return Ok(oUsers);

        }
    }
}
