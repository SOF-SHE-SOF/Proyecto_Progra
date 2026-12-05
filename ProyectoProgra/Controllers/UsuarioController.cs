using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Filters;
using ProyectoProgra.Models;
using ProyectoProgra.Services;

namespace ProyectoProgra.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly Service service = new Service();
        private const string ClaveSesion = "CedulaUsuario";

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
            if (string.Equals(context.ActionDescriptor.RouteValues["action"], nameof(Login), StringComparison.OrdinalIgnoreCase))
                return;
            if (HttpContext.Features.Get<ISessionFeature>()?.Session == null)
            {
                context.Result = StatusCode(503, "La sesión no está configurada. Contacte al administrador del sistema.");
                return;
            }
            if (string.IsNullOrEmpty(HttpContext.Session.GetString(ClaveSesion)))
                context.Result = RedirectToAction(nameof(Login));
        }

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(AccesoUsuario acceso)
        {
            if (!ModelState.IsValid)
                return View(acceso);
            if (HttpContext.Features.Get<ISessionFeature>()?.Session == null)
                return StatusCode(503, "La sesión no está configurada. Contacte al administrador del sistema.");

            try
            {
                var usuario = service.login(acceso.Cedula, acceso.Contrasena);
                HttpContext.Session.Clear();
                HttpContext.Session.SetString(ClaveSesion, usuario.Cedula);
                return RedirectToAction("Index", "Home");
            }
            catch (InvalidOperationException error)
            {
                ModelState.AddModelError(string.Empty, error.Message);
                return View(acceso);
            }
        }

        public ActionResult CambiarContrasena()
        {
            if (HttpContext.Features.Get<ISessionFeature>()?.Session == null)
                return StatusCode(503, "La sesión no está configurada. Contacte al administrador del sistema.");
            if (string.IsNullOrEmpty(HttpContext.Session.GetString(ClaveSesion)))
                return RedirectToAction(nameof(Login));
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CambiarContrasena(CambioContrasena cambio)
        {
            if (HttpContext.Features.Get<ISessionFeature>()?.Session == null)
                return StatusCode(503, "La sesión no está configurada. Contacte al administrador del sistema.");
            var cedula = HttpContext.Session.GetString(ClaveSesion);
            if (string.IsNullOrEmpty(cedula))
                return RedirectToAction(nameof(Login));
            if (!ModelState.IsValid)
                return View(cambio);
            try
            {
                service.actualizarContrasena(cedula, cambio.Contrasena);
                return RedirectToAction("Index", "Home");
            }
            catch (InvalidOperationException)
            {
                HttpContext.Session.Clear();
                return RedirectToAction(nameof(Login));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Salir()
        {
            if (HttpContext.Features.Get<ISessionFeature>()?.Session == null)
                return StatusCode(503, "La sesión no está configurada. Contacte al administrador del sistema.");
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }

        public ActionResult Index(string? nombre, string? cargo, string? estado)
        {
            ViewBag.Nombre = nombre;
            ViewBag.Cargo = cargo;
            ViewBag.Estado = estado;
            return View(service.mostrarUsuarios(nombre, cargo, estado));
        }

        public ActionResult Create()
        {
            return View(new Usuario());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Usuario usuario)
        {
            ValidarOpciones(usuario);
            if (!ModelState.IsValid)
                return View(usuario);

            try
            {
                service.agregarUsuario(usuario);
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException error)
            {
                ModelState.AddModelError(string.Empty, error.Message);
                return View(usuario);
            }
        }

        public ActionResult Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("Debe indicar la cédula.");
            try
            {
                return View(service.buscarUsuario(id));
            }
            catch (InvalidOperationException)
            {
                return NotFound("No se encontró el usuario.");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(string id, [Bind("Cedula,Nombre,Cargo,FechaRegistro,Estado")] Usuario usuario)
        {
            if (string.IsNullOrWhiteSpace(id) || id != usuario.Cedula)
                return BadRequest("La cédula no coincide.");
            ModelState.Remove(nameof(Usuario.Contrasena));
            ModelState.Remove(nameof(Usuario.ConfirmacionContrasena));
            ValidarOpciones(usuario);
            if (!ModelState.IsValid)
                return View(usuario);

            try
            {
                service.actualizarUsuario(usuario);
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException)
            {
                return NotFound("No se encontró el usuario.");
            }
        }

        // Busca y elimina el usuario seleccionado, como el Delete de Funcionario en Zara4.
        public ActionResult Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("Debe indicar la cédula.");
            try
            {
                service.eliminarUsuario(service.buscarUsuario(id));
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException)
            {
                return NotFound("No se encontró el usuario.");
            }
        }

        private void ValidarOpciones(Usuario usuario)
        {
            if (usuario.Cargo != "Administrador" && usuario.Cargo != "Cuidador" && usuario.Cargo != "Inspector")
                ModelState.AddModelError(nameof(Usuario.Cargo), "Seleccione un cargo válido.");
            if (usuario.Estado != "Activo" && usuario.Estado != "Inactivo")
                ModelState.AddModelError(nameof(Usuario.Estado), "Seleccione un estado válido.");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                service.Dispose();
            base.Dispose(disposing);
        }
    }
}
