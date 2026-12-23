using Clients.Data;
using Clients.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clients.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {

        [HttpPost]
        public async Task Post([FromBody] Report curReport)
        {
            await Report_Dal.Insert(curReport);
        }

        [HttpGet]
        public async Task<IEnumerable<Report>> Get()
        {
            return await Report_Dal.GetAll();
        }

        [HttpPut("{id}")]
        public async Task Put(int id, [FromBody] Report curorder)
        {
            await Report_Dal.Update(id, curorder);
        }

        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await Report_Dal.Delete(id);
        }
    }
}
