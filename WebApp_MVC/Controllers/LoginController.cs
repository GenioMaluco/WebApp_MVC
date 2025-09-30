
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using WebApp_MVC.Data;
using WebApp_MVC.Models;
namespace WebApp_MVC.Controllers
{
    public class LoginController : Controller
    {
        private readonly ConexionBD _conexionBD;

        public LoginController (ConexionBD cinexionBD)
        {
            _conexionBD = cinexionBD;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ValidarLogin(string email, string password)
        {
            try
            {
                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    TempData["Error"] = "Email y Contraseña son obligatorios";
                    return RedirectToAction("Index");
                }
                var usuario = _conexionBD.ValidarUsuario(email, password);

                if(usuario != null)
                {
                    if (!usuario.Activo)
                    {
                        TempData["Error"] = "El usuario no esta activo comuniquese con el administrador";
                        return RedirectToAction("Index");
                    }
                    //Guardar informacion del usuario
                    HttpContext.Session.SetString("UsuarioId",usuario.Id.ToString()); //Es necesario convertirlo en Tipo String
                    HttpContext.Session.SetString("email", usuario.Email);
                    HttpContext.Session.SetString("Nombre", usuario.Nombre);
                    HttpContext.Session.SetString("Activo", usuario.Activo.ToString());

                    TempData["Success"] = $"Bienvenido {usuario.Nombre}";

                    return RedirectToAction("Index","Home");
                }
                else
                {
                    TempData["Error"] = "Credenciales invalidas no coinciden";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al iniciar Sesion" + ex.Message;
                return RedirectToAction("Index");
            }
            
        }
        // GET: /Login/Registro
        [HttpGet]
        public IActionResult Registro()
        {
            var usuarioId = HttpContext.Session.GetString("UsuarioId");

            if (!string.IsNullOrEmpty(usuarioId))
            {
                return RedirectToAction("Index","Login");
            };

            return View();

        }
        // POST: /Login/Registro
        [HttpPost]
        public IActionResult Registro(string email, string password, string nombre)
        {
            
            try
            {
                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(nombre))
                {
                    TempData["Error"] = "Todos los campos son Obligatorios";
                    return RedirectToAction("Registro");
                }

                //Crear objeto usuario
                var usuario = new Usuario
                {
                    Email = email,
                    Password = password,
                    Nombre = nombre,
                    Activo = true
                };

                //Crear el usuario en la base de datos

                bool resultado = _conexionBD.CrearUsuario(usuario);

                if (resultado)
                {
                    TempData["Success"] = "Registro exitoso puedes inciiar sesion";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["Error"] = "Error al crear el usuario. Intente de nuevo.";
                    return RedirectToAction("Registro");
                }


            }
            catch (Exception ex)
            {
                TempData["Error"]= ex.Message;
                return RedirectToAction("Registro");
            }
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Success"] = "Sesion Cerrada de forma correcta";
            return RedirectToAction("Index","Home");
        }

    }
}
