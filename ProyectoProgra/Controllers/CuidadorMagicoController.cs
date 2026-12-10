using Microsoft.AspNetCore.Mvc;
using ProyectoProgra.Filtros;
using ProyectoProgra.Models;
using ProyectoProgra.Services;

namespace ProyectoProgra.Controllers
{
    [ValidarSesion]
    public class CuidadorMagicoController : Controller
    {
        private Service service;

        public CuidadorMagicoController()
        {
            service = new Service();
        }

        // GET: CuidadorMagicoController
        public ActionResult Index(string especialidad)
        {
            try
            {
                ViewBag.Especialidad = especialidad;
                if (string.IsNullOrEmpty(especialidad))
                    return View(service.mostrarCuidadores());
                else
                    return View(service.filtrarCuidadores(especialidad));
            }
            catch
            {
                return View(new List<CuidadorMagico>());
            }
        }

        // GET: CuidadorMagicoController/Create
        public ActionResult Create()
        {
            try
            {
                return View();
            }
            catch
            {
                return RedirectToAction("Index");
            }
        }

        // POST: CuidadorMagicoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CuidadorMagico cuidador)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    service.agregarCuidador(cuidador);
                    return RedirectToAction("Index");
                }
                else
                    return View(cuidador);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(cuidador);
            }
        }

        // GET: CuidadorMagicoController/Edit/CM-01
        public ActionResult Edit(string id)
        {
            try
            {
                var cuidadorEditado = service.buscarCuidador(id);
                return View(cuidadorEditado);
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        // POST: CuidadorMagicoController/Edit/CM-01
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CuidadorMagico cuidador)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    service.actualizarCuidador(cuidador);
                    return RedirectToAction("Index");
                }
                else
                    return View(cuidador);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(cuidador);
            }
        }

        // GET: CuidadorMagicoController/Delete/CM-01
        public ActionResult Delete(string id)
        {
            try
            {
                var cuidadorEliminado = service.buscarCuidador(id);
                service.eliminarCuidador(cuidadorEliminado);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index");
            }
        }
    }
}
