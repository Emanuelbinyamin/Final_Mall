using Clients.Data;
using Clients.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clients.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        [HttpPost]
        public async Task Post([FromBody] Category curCategory)
        {
            await Category_Dal.Insert(curCategory);
        }

        [HttpGet]
        public async Task<IEnumerable<Category>> Get()
        {
            return await Category_Dal.GetAll();
        }


        [HttpPut("{id}")]
        public async Task Put(int id, [FromBody] Category curCategory)
        {
            await Category_Dal.Update(id, curCategory);
        }

        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await Category_Dal.Delete(id);
        }
    }
}
