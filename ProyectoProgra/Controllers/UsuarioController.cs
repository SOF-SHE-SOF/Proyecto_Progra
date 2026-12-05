using Microsoft.AspNetCore.Mvc;
using ProyectoProgra.Models;
using ProyectoProgra.Services;

namespace ProyectoProgra.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly Service service = new Service();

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

        [HttpPost]
        [ValidateAntiForgeryToken]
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
