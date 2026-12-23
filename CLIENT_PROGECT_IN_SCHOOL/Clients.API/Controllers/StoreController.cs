using Clients.Data;
using Clients.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clients.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StoreController : ControllerBase
    {
        // GET: api/<ClientsController>
        [HttpGet]
        public async Task<IEnumerable<Store>> Get()
        {
            return await _Store_Dal.GetAll();
        }


        [HttpPut("{id}")]
        public async Task Put(int id, [FromBody] Store curStore)
        {
            await _Store_Dal.Update(id, curStore);
        }


    }
}
