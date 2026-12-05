using Microsoft.AspNetCore.Mvc;
using ProyectoProgra.Models;
using ProyectoProgra.Services;

namespace ProyectoProgra.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly Service service = new Service();

        // Muestra el formulario para ingresar con cédula y contraseña.
        public ActionResult Login()
        {
            return View(new Usuario());
        }

        // Comprueba las credenciales y el estado mediante la región de usuarios de Service.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login([Bind("Cedula,Contrasena")] Usuario usuario)
        {
            ModelState.Remove(nameof(Usuario.Nombre));
            ModelState.Remove(nameof(Usuario.Cargo));
            ModelState.Remove(nameof(Usuario.FechaRegistro));
            ModelState.Remove(nameof(Usuario.Estado));
            ModelState.Remove(nameof(Usuario.ConfirmacionContrasena));
            if (!ModelState.IsValid)
                return View(usuario);

            try
            {
                service.login(usuario.Cedula, usuario.Contrasena);
                return RedirectToAction("Index", "Home");
            }
            catch (InvalidOperationException error)
            {
                ModelState.AddModelError(string.Empty, error.Message);
                return View(usuario);
            }
        }

        // Abre el formulario para indicar la cédula y la nueva contraseña.
        public ActionResult CambiarContrasena()
        {
            return View(new Usuario());
        }

        // Valida la confirmación antes de actualizar la contraseña del usuario indicado.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CambiarContrasena([Bind("Cedula,Contrasena,ConfirmacionContrasena")] Usuario usuario)
        {
            ModelState.Remove(nameof(Usuario.Nombre));
            ModelState.Remove(nameof(Usuario.Cargo));
            ModelState.Remove(nameof(Usuario.FechaRegistro));
            ModelState.Remove(nameof(Usuario.Estado));
            if (!ModelState.IsValid)
                return View(usuario);
            try
            {
                service.actualizarContrasena(usuario.Cedula, usuario.Contrasena);
                return RedirectToAction("Index", "Home");
            }
            catch (InvalidOperationException error)
            {
                ModelState.AddModelError(string.Empty, error.Message);
                return View(usuario);
            }
        }

        // Envía a la vista los usuarios que coinciden con los filtros.
        public ActionResult Index(string? nombre, string? cargo, string? estado)
        {
            ViewBag.Nombre = nombre;
            ViewBag.Cargo = cargo;
            ViewBag.Estado = estado;
            return View(service.mostrarUsuarios(nombre, cargo, estado));
        }

        // Abre el formulario para registrar un usuario.
        public ActionResult Create()
        {
            return View(new Usuario());
        }

        // Valida los datos y agrega el usuario mediante Service.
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

        // Busca por cédula el usuario que se va a editar.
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

        // Actualiza los campos permitidos sin cambiar la cédula ni la contraseña.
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

        // Comprueba que cargo y estado pertenezcan a las opciones del enunciado.
        private void ValidarOpciones(Usuario usuario)
        {
            if (usuario.Cargo != "Administrador" && usuario.Cargo != "Cuidador" && usuario.Cargo != "Inspector")
                ModelState.AddModelError(nameof(Usuario.Cargo), "Seleccione un cargo válido.");
            if (usuario.Estado != "Activo" && usuario.Estado != "Inactivo")
                ModelState.AddModelError(nameof(Usuario.Estado), "Seleccione un estado válido.");
        }

        // Cierra el contexto de datos cuando termina el controlador.
        protected override void Dispose(bool disposing)
        {
            if (disposing)
                service.Dispose();
            base.Dispose(disposing);
        }
    }
}
