using Microsoft.AspNetCore.Mvc;
using ProyectoProgra.Filtros;
using ProyectoProgra.Models;
using ProyectoProgra.Services;

namespace ProyectoProgra.Controllers
{
    [ValidarSesion]
    public class ReservaController : Controller
    {
        private Service service;

        public ReservaController()
        {
            service = new Service();
        }

        // GET: ReservaController
        public ActionResult Index(string tipoHabitat)
        {
            try
            {
                ViewBag.TipoHabitat = tipoHabitat;
                if (string.IsNullOrEmpty(tipoHabitat))
                    return View(service.mostrarReservas());
                else
                    return View(service.filtrarReservas(tipoHabitat));
            }
            catch
            {
                return View(new List<Reserva>());
            }
        }

        // GET: ReservaController/Create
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

        // POST: ReservaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Reserva reserva)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    service.agregarReserva(reserva);
                    return RedirectToAction("Index");
                }
                else
                    return View(reserva);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(reserva);
            }
        }

        // GET: ReservaController/Edit/RM-01
        public ActionResult Edit(string id)
        {
            try
            {
                var reservaEditada = service.buscarReserva(id);
                return View(reservaEditada);
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        // POST: ReservaController/Edit/RM-01
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Reserva reserva)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    service.actualizarReserva(reserva);
                    return RedirectToAction("Index");
                }
                else
                    return View(reserva);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(reserva);
            }
        }

        // GET: ReservaController/Delete/RM-01
        public ActionResult Delete(string id)
        {
            try
            {
                var reservaEliminada = service.buscarReserva(id);
                service.eliminarReserva(reservaEliminada);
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
