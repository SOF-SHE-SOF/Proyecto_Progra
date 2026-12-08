using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProyectoProgra.Models;
using ProyectoProgra.Services;

namespace ProyectoProgra.Controllers
{
    public class CriaturaMagicaController : Controller
    {
        private Service service;

        public CriaturaMagicaController()
        {
            service = new Service();
        }

        // Carga las listas desplegables con los nombres de las reservas y de los cuidadores
        private void cargarListas()
        {
            ViewBag.Reservas = new SelectList(service.nombresReservas());
            ViewBag.Cuidadores = new SelectList(service.nombresCuidadores());
        }

        // GET: CriaturaMagicaController
        public ActionResult Index(string categoria)
        {
            ViewBag.Categoria = categoria;
            if (string.IsNullOrEmpty(categoria))
                return View(service.mostrarCriaturas());
            else
                return View(service.filtrarCriaturas(categoria));
        }

        // GET: CriaturaMagicaController/CreateDomestica
        public ActionResult CreateDomestica()
        {
            try
            {
                cargarListas();
                return View(new CriaturaDomestica());
            }
            catch
            {
                return RedirectToAction("Index");
            }
        }

        // POST: CriaturaMagicaController/CreateDomestica
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateDomestica(CriaturaDomestica criaturaDomestica)
        {
            ValidarOpciones(criaturaDomestica, "Doméstica");
            try
            {
                if (ModelState.IsValid)
                {
                    service.agregarCriatura(criaturaDomestica);
                    return RedirectToAction("Index");
                }
                cargarListas();
                return View(criaturaDomestica);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);
                cargarListas();
                return View(criaturaDomestica);
            }
        }

        // GET: CriaturaMagicaController/CreateSalvaje
        public ActionResult CreateSalvaje()
        {
            try
            {
                cargarListas();
                return View(new CriaturaSalvaje());
            }
            catch
            {
                return RedirectToAction("Index");
            }
        }

        // POST: CriaturaMagicaController/CreateSalvaje
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateSalvaje(CriaturaSalvaje criaturaSalvaje)
        {
            ValidarOpciones(criaturaSalvaje, "Salvaje");
            try
            {
                if (ModelState.IsValid)
                {
                    service.agregarCriatura(criaturaSalvaje);
                    return RedirectToAction("Index");
                }
                cargarListas();
                return View(criaturaSalvaje);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);
                cargarListas();
                return View(criaturaSalvaje);
            }
        }

        // GET: CriaturaMagicaController/CreatePeligrosa
        public ActionResult CreatePeligrosa()
        {
            try
            {
                cargarListas();
                return View(new CriaturaPeligrosa());
            }
            catch
            {
                return RedirectToAction("Index");
            }
        }

        // POST: CriaturaMagicaController/CreatePeligrosa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreatePeligrosa(CriaturaPeligrosa criaturaPeligrosa)
        {
            ValidarOpciones(criaturaPeligrosa, "Peligrosa");
            try
            {
                if (ModelState.IsValid)
                {
                    service.agregarCriatura(criaturaPeligrosa);
                    return RedirectToAction("Index");
                }
                cargarListas();
                return View(criaturaPeligrosa);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);
                cargarListas();
                return View(criaturaPeligrosa);
            }
        }

        // GET: CriaturaMagicaController/Edit/CRI-01
        // Abre el formulario que corresponde a la categoría de la criatura
        public ActionResult Edit(string id)
        {
            try
            {
                var criaturaEditada = service.buscarCriatura(id);
                cargarListas();
                if (criaturaEditada is CriaturaDomestica)
                    return View("EditDomestica", criaturaEditada);
                else if (criaturaEditada is CriaturaSalvaje)
                    return View("EditSalvaje", criaturaEditada);
                else
                    return View("EditPeligrosa", criaturaEditada);
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        // POST: CriaturaMagicaController/EditDomestica/CRI-01
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditDomestica(CriaturaDomestica criaturaDomestica)
        {
            ValidarOpciones(criaturaDomestica, "Doméstica");
            try
            {
                if (ModelState.IsValid)
                {
                    service.actualizarCriatura(criaturaDomestica);
                    return RedirectToAction("Index");
                }
                cargarListas();
                return View(criaturaDomestica);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);
                cargarListas();
                return View(criaturaDomestica);
            }
        }

        // POST: CriaturaMagicaController/EditSalvaje/CRI-01
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditSalvaje(CriaturaSalvaje criaturaSalvaje)
        {
            ValidarOpciones(criaturaSalvaje, "Salvaje");
            try
            {
                if (ModelState.IsValid)
                {
                    service.actualizarCriatura(criaturaSalvaje);
                    return RedirectToAction("Index");
                }
                cargarListas();
                return View(criaturaSalvaje);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);
                cargarListas();
                return View(criaturaSalvaje);
            }
        }

        // POST: CriaturaMagicaController/EditPeligrosa/CRI-01
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditPeligrosa(CriaturaPeligrosa criaturaPeligrosa)
        {
            ValidarOpciones(criaturaPeligrosa, "Peligrosa");
            try
            {
                if (ModelState.IsValid)
                {
                    service.actualizarCriatura(criaturaPeligrosa);
                    return RedirectToAction("Index");
                }
                cargarListas();
                return View(criaturaPeligrosa);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);
                cargarListas();
                return View(criaturaPeligrosa);
            }
        }

        // GET: CriaturaMagicaController/Delete/CRI-01
        public ActionResult Delete(string id)
        {
            try
            {
                var criaturaEliminada = service.buscarCriatura(id);
                service.eliminarCriatura(criaturaEliminada);
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }
        }

        // Comprueba las opciones indicadas en el enunciado antes de guardar.
        private void ValidarOpciones(CriaturaMagica criatura, string categoria)
        {
            if (criatura.NivelExtincion != "Bajo" && criatura.NivelExtincion != "Medio" && criatura.NivelExtincion != "Alto")
                ModelState.AddModelError(nameof(CriaturaMagica.NivelExtincion), "Seleccione un nivel de extinción válido.");
            if (criatura.TipoAlimentacion != "Herbívora" && criatura.TipoAlimentacion != "Carnívora" && criatura.TipoAlimentacion != "Omnívora")
                ModelState.AddModelError(nameof(CriaturaMagica.TipoAlimentacion), "Seleccione un tipo de alimentación válido.");
            if (criatura.Categoria != categoria)
                ModelState.AddModelError(nameof(CriaturaMagica.Categoria), "La categoría no corresponde a la criatura.");
            // Valida también las opciones propias de cada categoría.
            if (criatura is CriaturaDomestica domestica &&
                domestica.NivelDocilidad != "Bajo" && domestica.NivelDocilidad != "Medio" && domestica.NivelDocilidad != "Alto")
                ModelState.AddModelError(nameof(CriaturaDomestica.NivelDocilidad), "Seleccione un nivel de docilidad válido.");
            if (criatura is CriaturaPeligrosa peligrosa &&
                peligrosa.RequierePermisoEspecial != "Sí" && peligrosa.RequierePermisoEspecial != "No")
                ModelState.AddModelError(nameof(CriaturaPeligrosa.RequierePermisoEspecial), "Seleccione una opción de permiso especial válida.");
        }
    }
}