using ANI.WebAPI.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ANI.WebAPI.Controllers
{
    public class AccountController : Controller
    {
        // GET: AccountController
        [ApiController]
        [Route("api/[controller]")]
        public class AccountController : ControllerBase
        {
            [HttpPost("login")]
            public IActionResult Login([FromBody] LoginDTO login)
            {
                // Por ahora, lógica de prueba (Luego conectamos con Identity)
                if (login.Email == "admin@ani.gob.gt" && login.Password == "Admin123*")
                {
                    return Ok(new { token = "TOKEN_DE_PRUEBA", user = login.Email, role = "Supervisor" });
                }
                return Unauthorized("Usuario o contraseña incorrectos");
            }
        }
    }
}
