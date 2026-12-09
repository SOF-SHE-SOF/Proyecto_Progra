using Microsoft.AspNetCore.Mvc;
using ProyectoProgra.Filtros;
using ProyectoProgra.Models;
using ProyectoProgra.Services;

namespace ProyectoProgra.Controllers
{
    public class UsuarioController : Controller
    {
        private Service service;

        public UsuarioController()
        {
            service = new Service();
        }

        // GET: UsuarioController/Login
        // También se usa para "Salir": se borra la sesión del usuario
        public ActionResult Login()
        {
            HttpContext.Session.Clear();
            return View();
        }

        // POST: UsuarioController/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(Usuario usuario)
        {
            try
            {
                var usuarioLogueado = service.loginUsuario(usuario.Cedula, usuario.Contrasena);
                // Se guarda la cédula en la sesión para poder entrar a las demás pantallas
                HttpContext.Session.SetString("Usuario", usuarioLogueado.Cedula);
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // GET: UsuarioController/CambiarContrasena
        [ValidarSesion]
        public ActionResult CambiarContrasena()
        {
            return View();
        }

        // POST: UsuarioController/CambiarContrasena
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidarSesion]
        public ActionResult CambiarContrasena(Usuario usuario)
        {
            try
            {
                service.actualizarContrasena(usuario.Cedula, usuario.Contrasena, usuario.ConfirmacionContrasena);
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // GET: UsuarioController
        [ValidarSesion]
        public ActionResult Index(string nombre, string cargo, string estado)
        {
            try
            {
                ViewBag.Nombre = nombre;
                ViewBag.Cargo = cargo;
                ViewBag.Estado = estado;
                if (string.IsNullOrEmpty(nombre) && string.IsNullOrEmpty(cargo) && string.IsNullOrEmpty(estado))
                    return View(service.mostrarUsuarios());
                else
                    return View(service.filtrarUsuarios(nombre, cargo, estado));
            }
            catch
            {
                return View(new List<Usuario>());
            }
        }

        // GET: UsuarioController/Create
        [ValidarSesion]
        public ActionResult Create()
        {
            try
            {
                return View(new Usuario());
            }
            catch
            {
                return RedirectToAction("Index");
            }
        }

        // POST: UsuarioController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidarSesion]
        public ActionResult Create(Usuario usuario)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    service.agregarUsuario(usuario);
                    return RedirectToAction("Index");
                }
                else
                    return View(usuario);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(usuario);
            }
        }

        // GET: UsuarioController/Edit/111111111
        [ValidarSesion]
        public ActionResult Edit(string id)
        {
            try
            {
                var usuarioEditado = service.buscarUsuario(id);
                return View(usuarioEditado);
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        // POST: UsuarioController/Edit/111111111
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidarSesion]
        public ActionResult Edit(Usuario usuario)
        {
            try
            {
                // La contraseña no se actualiza aquí, se cambia en "Cambiar contraseña"
                ModelState.Remove("Contrasena");
                ModelState.Remove("ConfirmacionContrasena");
                if (ModelState.IsValid)
                {
                    service.actualizarUsuario(usuario);
                    return RedirectToAction("Index");
                }
                else
                    return View(usuario);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(usuario);
            }
        }

        // GET: UsuarioController/Delete/111111111
        [ValidarSesion]
        public ActionResult Delete(string id)
        {
            try
            {
                var usuarioEliminado = service.buscarUsuario(id);
                service.eliminarUsuario(usuarioEliminado);
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }
    }
}
