using Microsoft.AspNetCore.Mvc;
using Clients.Model;
using Clients.Data;

namespace Clients.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        [HttpPost]
        public async Task Post([FromBody] Client curClient)
        {
            await Client_Dal.Insert(curClient);

        }

        [HttpGet]
        public async Task<IEnumerable<Client>> Get()
        {
            return await Client_Dal.GetAll();
        }

        [HttpGet("GetByEmail/{email}")]
        public async Task<Client?> GetByEmail(string email)
        {
            return await Client_Dal.GetByEmail(email);
        }
        [HttpGet("GetByPassword/{password}")]
        public async Task<Client?> GetByPassword(string password)
        {
            return await Client_Dal.GetByPassword(password);
        }
        [HttpGet("GetByName/{name}")]
        public async Task<Client?> GetByName(string name)
        {
            return await Client_Dal.GetByName(name);
        }



        [HttpPut("{id}")]
        public async Task Put(int id, [FromBody] Client curClient)
        {
            await Client_Dal.Update(id, curClient);
        }

    }
}
