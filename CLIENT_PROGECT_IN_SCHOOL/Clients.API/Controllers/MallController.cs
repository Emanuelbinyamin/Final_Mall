using Clients.Model;
using Microsoft.AspNetCore.Mvc;
using Clients.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Clients.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MallController : ControllerBase
    {
        [HttpPost]
        public async Task Post([FromBody] Mall curMall)
        {
            await Mall_Dal.Insert(curMall);
        }

        [HttpGet]
        public async Task<IEnumerable<Mall>> Get()
        {
            return await Mall_Dal.GetAll();
        }


    }
}

