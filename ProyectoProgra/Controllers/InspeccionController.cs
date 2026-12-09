using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProyectoProgra.Filtros;
using ProyectoProgra.Models;
using ProyectoProgra.Services;

namespace ProyectoProgra.Controllers
{
    [ValidarSesion]
    public class InspeccionController : Controller
    {
        private Service service;

        public InspeccionController()
        {
            service = new Service();
        }

        // Llena la lista de reservas del formulario
        private void cargarReservas()
        {
            ViewBag.Reservas = new SelectList(service.mostrarReservas(), "NombreReserva", "NombreReserva");
        }

        // GET: InspeccionController
        public ActionResult Index(string estado)
        {
            try
            {
                ViewBag.Estado = estado;
                if (string.IsNullOrEmpty(estado))
                    return View(service.mostrarInspecciones());
                else
                    return View(service.filtrarInspecciones(estado));
            }
            catch
            {
                return View(new List<Inspeccion>());
            }
        }

        // GET: InspeccionController/Create
        public ActionResult Create()
        {
            try
            {
                cargarReservas();
                return View();
            }
            catch
            {
                return RedirectToAction("Index");
            }
        }

        // POST: InspeccionController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Inspeccion inspeccion)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    service.agregarInspeccion(inspeccion);
                    return RedirectToAction("Index");
                }
                else
                {
                    cargarReservas();
                    return View(inspeccion);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                cargarReservas();
                return View(inspeccion);
            }
        }

        // GET: InspeccionController/Edit/INS-01
        public ActionResult Edit(string id)
        {
            try
            {
                var inspeccionEditada = service.buscarInspeccion(id);
                cargarReservas();
                return View(inspeccionEditada);
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        // POST: InspeccionController/Edit/INS-01
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Inspeccion inspeccion)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    service.actualizarInspeccion(inspeccion);
                    return RedirectToAction("Index");
                }
                else
                {
                    cargarReservas();
                    return View(inspeccion);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                cargarReservas();
                return View(inspeccion);
            }
        }

        // GET: InspeccionController/Delete/INS-01
        public ActionResult Delete(string id)
        {
            try
            {
                var inspeccionEliminada = service.buscarInspeccion(id);
                service.eliminarInspeccion(inspeccionEliminada);
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }
    }
}
