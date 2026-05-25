using Microsoft.AspNetCore.Mvc;

namespace LAVASMARTSERVER.Controllers
{

    [ApiController]
    [Route("api/[controller]")]

    public class CodigoCOntroller : ControllerBase
    {

        private static List<string> codigosValidos = new List<string>
        {
            "1234",
            "5678",
            "9999"
        };
        [HttpPost("validar")]
        public IActionResult ValidarCodigo([FromBody] CodigoRequest request)
        {
            bool valido = codigosValidos.Contains(request.Codigo);

            return Ok(new { valido = valido });



        }

    } 

    public class CodigoRequest
    {
        public string Codigo {get ; set;}

    }





}