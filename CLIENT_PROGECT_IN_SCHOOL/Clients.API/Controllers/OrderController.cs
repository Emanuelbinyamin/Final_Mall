using Clients.Model;
using Microsoft.AspNetCore.Mvc;
using Clients.Data;

namespace Clients.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {

        [HttpPost]
        public async Task Post([FromBody] Order curOrder)
        {
            await _Order_Dal.Insert(curOrder);
        }

        [HttpGet]
        public async Task<IEnumerable<Order>> Get()
        {
            return await _Order_Dal.GetAll();
        }

        // PUT api/<OrdersController>/5
        [HttpPut("{id}")]
        public async Task Put(int id, [FromBody] Order curorder)
        {
            await _Order_Dal.Update(id, curorder);
        }

        // DELETE api/<OrdersController>/5
        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await _Order_Dal.Delete(id);
        }
    }
}
