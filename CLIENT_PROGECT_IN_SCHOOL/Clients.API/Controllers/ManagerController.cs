using Clients.Data;
using Clients.Model;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Clients.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ManagerController : ControllerBase
    {

        [HttpPost]
        public async Task Post([FromBody] Manager curManager)
        {
            await Manager_Dal.Insert(curManager);
        }

        //the manger doent have get by name becasue for this project there is only one manager
        [HttpGet]
        public async Task<IEnumerable<Manager>> Get()
        {
            return await Manager_Dal.GetAll();
        }

        [HttpGet("GetByEmail/{email}")]
        public async Task<Manager> GetByEmail(string email)
        {
            return await Manager_Dal.GetByEmail(email);
        }
        [HttpGet("GetByPassword/{password}")]
        public async Task<Manager?> GetByPassword(string password)
        {
            return await Manager_Dal.GetByPassword(password);
        }


        [HttpPut("{id}")]
        public async Task Put(int id, [FromBody] Manager curManager)
        {
            await Manager_Dal.Update(id, curManager);
        }
    }
}
