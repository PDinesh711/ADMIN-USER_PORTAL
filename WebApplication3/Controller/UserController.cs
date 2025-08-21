using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication3.Database;
using WebApplication3.Models;

namespace WebApplication3.Controller
{
    [Route("api/User")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly DatabaseDbContext databaseDbContext;
        public UserController(DatabaseDbContext _databaseDbContext)
        {
            databaseDbContext = _databaseDbContext;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<User> create([FromBody] User user)
        {
            if (user == null) 
            {
                return NotFound();
            }
            else
            {
                databaseDbContext.Add(user);
                databaseDbContext.SaveChanges();
                return Ok("User Added to Portal :" + user.Name);
            }
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<User> getAll()
        {
            var getAll = databaseDbContext.users.ToList();
            if(getAll == null)
            {
                return NoContent();
            }
            else
            {
                return Ok(getAll);
            }
        }

        [HttpGet("id")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<User> get(int id)
        {
            var getById = databaseDbContext.users.Find(id);
            if (id != 0)
            {
                if(getById == null)
                {
                    return NoContent();
                }
                else
                {
                    return Ok(getById);
                }
            }
            else
            {
                return NotFound();
            }
        }
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<User> update(int id , [FromBody] User user)
        {
            var oldUser = databaseDbContext.users.Find(id);
            if(id!=0 && user != null)
            {
                oldUser.Name= user.Name;
                oldUser.Email= user.Email;
                oldUser.Password= user.Password;
                oldUser.EmailConfirmed= user.EmailConfirmed;
                oldUser.Password = user.Password;

                databaseDbContext.users.Update(oldUser);
                databaseDbContext.SaveChanges();
                return Ok(oldUser);
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<User> delete(int id) 
        {
            var deleteById = databaseDbContext.users.Find(id);
            databaseDbContext.users.Remove(deleteById);
            databaseDbContext.SaveChanges();
            return Ok("deleted Successfully "+deleteById.Name);

            

            //if (deleteById != null)
            //{
            //   if(id != 0)
            //    {
            //        var del = databaseDbContext.users.Remove(deleteById);
            //        databaseDbContext.SaveChanges();
            //        return Ok(del);
            //    }
            //    else
            //    {
            //        return BadRequest();
            //    }
            //}
            //else
            //{
            //    return NoContent();
            //}
        }
    }
}
