using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionnaireAPI.Controllers
{
    [ApiController]
    [Route("api")]
    public class ApiController : ControllerBase
    {
        // Endpoint test accessible avec token délégué
        [Authorize]
        [HttpGet("test")]
        public IActionResult TestApi()
        {
            return Ok(new
            {
                message = "Hello depuis votre API Gestionnaire des fichiers!",
                timestamp = DateTime.UtcNow
            });
        }
    }
}
