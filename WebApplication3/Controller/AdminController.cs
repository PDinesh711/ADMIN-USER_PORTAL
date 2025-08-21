using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;
using WebApplication3.Database;
using WebApplication3.Models;

namespace WebApplication3.Controller
{
    [Route("api/Admin")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly DatabaseDbContext databaseDbContext;

        public AdminController(DatabaseDbContext _databaseDbContext)
        {
           databaseDbContext = _databaseDbContext;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<Admin> create([FromBody] Admin admin) 
        {
            if (admin != null) 
            {
                databaseDbContext.Add(admin);
                databaseDbContext.SaveChanges();
                return Ok("SuccessFully Added to Portal : " + admin.Name);
            }
            else
            {
                return NoContent();
            }
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<Admin> getAll()
        {
           var admins= databaseDbContext.admins.ToList();
            return Ok(admins);
        }

        [HttpGet("id")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<Admin> get(int id)
        {
            if(id != 0)
            {
                var getbyId = databaseDbContext.admins.Find(id);
                return Ok(getbyId);
            }
            else
            {
                return NoContent();
            }
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<Admin> update(int id , [FromBody] Admin admin)
        {
            if(admin != null && id != 0)
            {
                var oldAdmin = databaseDbContext.admins.Find(id);

                oldAdmin.Name = admin.Name;
                oldAdmin.Email = admin.Email;
                oldAdmin.Role = admin.Role;
                oldAdmin.Phone = admin.Phone;
                oldAdmin.Country = admin.Country;

                databaseDbContext.admins.Update(oldAdmin);
                databaseDbContext.SaveChanges();
                return Ok(oldAdmin);
            }
            else
            {
                return NoContent();
            }

        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult<Admin> delete(int id) 
        {
            if(id != 0)
            {
                var deletebyId = databaseDbContext.admins.Find(id);
                databaseDbContext.admins.Remove(deletebyId);
                databaseDbContext.SaveChanges();
                return Ok(deletebyId);
            }
            else
            {
                return NoContent();
            }
        }
    }
}
