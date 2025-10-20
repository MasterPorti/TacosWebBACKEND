using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BACKEND.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TacosController : ControllerBase
    {

        private static List<Taco> tacos = new List<Taco>();

        [HttpPost("/addtacos")]

        public ActionResult<Taco> AddTaco(Taco tacoResivido)
        {
            tacos.Add(tacoResivido);
            return Ok(tacoResivido);
        }

        [HttpGet("/all")]

        public ActionResult<List<Taco>> GetAllTacos()
        {
            return Ok(tacos);
        }

        [HttpGet("/taco/{id}")]

        public ActionResult<Taco> GetTacoById(Guid id)
        {
            var taco = tacos.FirstOrDefault(t => t.Id == id);
            if (taco == null)
            {
                return NotFound();
            }
            return Ok(taco);
        }

        [HttpDelete("/deletetaco/{id}")]

        public ActionResult DeleteTaco(Guid id) {
            var taco = tacos.FirstOrDefault(taco => taco.Id == id); if (taco == null)
            {
                return NotFound();

            } return Ok(taco);
        }

            }
}
