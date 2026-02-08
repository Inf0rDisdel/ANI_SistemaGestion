using Microsoft.AspNetCore.Mvc;

namespace ANI.Web.Controllers
{
    public class AccountController : Controller
    {
        // Esta es la vista del diseño bonito que hicimos
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Esta es la lógica que se dispara al dar clic al botón
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            // Por ahora, validación simple para que puedas avanzar
            if (email == "admin@ani.gob.gt" && password == "Admin123*")
            {
                // Si es correcto, lo mandamos al Index del HomeController
                return RedirectToAction("Index", "Home");
            }

            // Si falla, volvemos a mostrar el login con un error
            ViewBag.Error = "Credenciales incorrectas";
            return View();
        }
    }
}