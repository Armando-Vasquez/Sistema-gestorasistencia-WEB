using GestorAsistencia.Models.estudiante;
using GestorAsistencia.Models.materia;
using GestorAsistencia.Models.usuario;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GestorAsistencia.Controllers
{
    public class EstudianteController : Controller
    {
        private estudianteContext db = new estudianteContext();

        public ActionResult Index(int page = 1, int pageSize = 10)
        {
            // Total de registros
            int totalEstudiantes = db.estudiantes.Count();

            // Calcular cuántos registros saltar
            int skip = (page - 1) * pageSize;

            // Obtener los estudiantes paginados
            var estudiantes = db.estudiantes
                .OrderBy(e => e.carnet)
                .Skip(skip)
                .Take(pageSize)
                .ToList();

            // Cargar las secciones para cada estudiante
            foreach (var estudiante in estudiantes)
            {
                var seccionIds = db.seccionEstudiantes
                    .Where(se => se.carnet == estudiante.carnet)
                    .Select(se => se.idSeccionMateria)
                    .ToList();

                estudiante.Secciones = db.seccionMaterias
                    .Where(sm => seccionIds.Contains(sm.idSeccionMateria))
                    .ToList();
            }

            // Calcular el número total de páginas
            int totalPages = (int)Math.Ceiling((double)totalEstudiantes / pageSize);

            // Enviar datos de paginación a la vista usando ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.PageSize = pageSize;

            return View(estudiantes);
        }

        // ActionResult para mostrar la vista de crear estudiante
        public ActionResult Create()
        {
            // Inicializar un nuevo usuario con valores predeterminados y listas para los dropdowns
            var nuevoEstudiante = new estudiante();
            return View(nuevoEstudiante);
        }

        // ActionResult para guardar el nuevo estudiante
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "carnet,nombre,carrera,email,activo")] estudiante estudiante)
        {
            // Validamos el modelo para poder guardarlo
            if (ModelState.IsValid)
            {
                try
                {
                    // Guardamos los datos del nuevo estudiante en la base de datos
                    db.estudiantes.Add(estudiante);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al guardar: " + ex.Message);
                }
            }

            return View(estudiante);
        }

        // ActionResult para mostrar la vista de editar estudiante
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            estudiante estudiante = db.estudiantes.Find(id);

            if (estudiante == null)
            {
                return HttpNotFound();
            }

            return View(estudiante);
        }

        // ActionResult para editar los datos del estudiante
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "carnet,nombre,carrera,email,activo")] estudiante estudiante)
        {
            // Validamos el modelo para poder guardarlo
            if (ModelState.IsValid)
            {
                try
                {
                    // Desconectar la entidad original del contexto
                    db.Entry(estudiante).State = EntityState.Detached;
                    // Volver a adjuntar la entidad con el estado modificado
                    db.Entry(estudiante).State = EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                }
            }

            return View(estudiante);
        }

        // ActionResult para mostrar la vista de crear la seccion para un estudiante
        public ActionResult CreateEstudianteSeccion()
        {
            // Cargar las listas desplegables para la vista
            var viewModel = new EstudianteViewModel
            {
                EstudiantesDisponibles = db.estudiantes.Where(e => e.activo).Select(e => new SelectListItem
                {
                    Value = e.carnet,
                    Text = e.carnet + " - " + e.nombre  // Mostrar carnet + nombre para mejor identificación
                }).ToList(),

                SeccionesDisponibles = db.seccionMaterias.Select(sm => new SelectListItem
                {
                    Value = sm.idSeccionMateria,
                    Text = sm.idSeccionMateria + " - " + sm.Materia.nombreMateria + " (" + sm.CicloAcademico.nombre + ")"
                }).ToList(),
            };

            return View(viewModel);
        }

        // ActionResult para guardar la nueva inscripción de estudiante a sección
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateEstudianteSeccion(EstudianteViewModel viewModel)
        {
            // Recargar los datos de los dropdowns para mantenerlos en caso de error
            viewModel.EstudiantesDisponibles = db.estudiantes.Where(e => e.activo).Select(e => new SelectListItem
            {
                Value = e.carnet,
                Text = e.carnet + " - " + e.nombre,
                Selected = (e.carnet == viewModel.SelectedEstudianteCarnet)
            }).ToList();

            viewModel.SeccionesDisponibles = db.seccionMaterias.Select(sm => new SelectListItem
            {
                Value = sm.idSeccionMateria,
                Text = sm.idSeccionMateria + " - " + sm.Materia.nombreMateria + " (" + sm.CicloAcademico.nombre + ")",
                Selected = (sm.idSeccionMateria == viewModel.SelectedSeccionMateriaId)
            }).ToList();

            // Validar que se haya seleccionado un estudiante
            if (string.IsNullOrEmpty(viewModel.SelectedEstudianteCarnet))
            {
                ModelState.AddModelError("SelectedEstudianteCarnet", "Debe seleccionar un estudiante");
            }
            else
            {
                // Asignar el carnet del estudiante seleccionado a la nueva inscripción
                viewModel.NuevaInscripcion.carnet = viewModel.SelectedEstudianteCarnet;
            }

            // Validar que se haya seleccionado una sección
            if (string.IsNullOrEmpty(viewModel.SelectedSeccionMateriaId))
            {
                ModelState.AddModelError("SelectedSeccionMateriaId", "Debe seleccionar una sección");
            }
            else
            {
                // Asignar el ID de la sección seleccionada a la nueva inscripción
                viewModel.NuevaInscripcion.idSeccionMateria = viewModel.SelectedSeccionMateriaId;
            }

            // Validar que se ha ingresado un ID para la inscripción
            if (string.IsNullOrEmpty(viewModel.NuevaInscripcion.idEstudianteSeccion))
            {
                ModelState.AddModelError("NuevaInscripcion.idEstudianteSeccion", "El ID de inscripción es obligatorio");
            }
            else
            {
                // Verificar si ya existe una inscripción con el mismo ID
                bool idExistente = db.seccionEstudiantes.Any(se =>
                    se.idEstudianteSeccion == viewModel.NuevaInscripcion.idEstudianteSeccion);

                if (idExistente)
                {
                    TempData["Error"] = "El estudiante ya esta inscrito en esta seccion";
                }
            }

            // Limpiar errores específicos del modelo que vamos a gestionar manualmente
            if (ModelState["NuevaInscripcion.carnet"] != null)
                ModelState["NuevaInscripcion.carnet"].Errors.Clear();

            if (ModelState["NuevaInscripcion.idSeccionMateria"] != null)
                ModelState["NuevaInscripcion.idSeccionMateria"].Errors.Clear();

            // Validar si el modelo es válido
            if (ModelState.IsValid)
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // Validar que el estudiante existe
                        var estudianteExistente = db.estudiantes.Find(viewModel.SelectedEstudianteCarnet);
                        if (estudianteExistente == null)
                        {
                            ModelState.AddModelError("SelectedEstudianteCarnet", "El estudiante seleccionado no existe");
                            return View(viewModel);
                        }

                        // Validar que la sección existe
                        var seccionExistente = db.seccionMaterias.Find(viewModel.SelectedSeccionMateriaId);
                        if (seccionExistente == null)
                        {
                            ModelState.AddModelError("SelectedSeccionMateriaId", "La sección seleccionada no existe");
                            return View(viewModel);
                        }

                        // Verificar si ya existe una inscripción para el mismo estudiante y sección
                        bool inscripcionExistente = db.seccionEstudiantes.Any(se =>
                            se.carnet == viewModel.SelectedEstudianteCarnet &&
                            se.idSeccionMateria == viewModel.SelectedSeccionMateriaId);

                        if (inscripcionExistente)
                        {
                            TempData["Error"] = "El estudiante ya esta inscrito en esta seccion";
                            return View(viewModel);
                        }

                        // Crear una nueva instancia de seccionEstudiante con los valores correctos
                        seccionEstudiante nuevaInscripcion = new seccionEstudiante
                        {
                            idEstudianteSeccion = viewModel.NuevaInscripcion.idEstudianteSeccion,
                            carnet = viewModel.SelectedEstudianteCarnet,
                            idSeccionMateria = viewModel.SelectedSeccionMateriaId
                        };

                        // Agregar la nueva inscripción
                        db.seccionEstudiantes.Add(nuevaInscripcion);
                        db.SaveChanges();
                        transaction.Commit();

                        // Redirigir después de una operación exitosa
                        return RedirectToAction("Index");
                    }
                    catch (DbEntityValidationException ex)
                    {
                        transaction.Rollback();

                        // Mostrar detalles específicos de errores de validación
                        foreach (var entityValidationError in ex.EntityValidationErrors)
                        {
                            foreach (var validationError in entityValidationError.ValidationErrors)
                            {
                                string propertyName = validationError.PropertyName;
                                // Para errores de propiedades anidadas
                                if (!propertyName.StartsWith("NuevaInscripcion."))
                                    propertyName = "NuevaInscripcion." + propertyName;

                                ModelState.AddModelError(propertyName, validationError.ErrorMessage);
                            }
                        }
                    }
                    catch (DbUpdateException ex)
                    {
                        transaction.Rollback();

                        // Manejar errores de unicidad o restricciones de base de datos
                        if (ex.InnerException != null && ex.InnerException.InnerException != null)
                        {
                            // Generalmente, cuando hay un problema de índice único o llave foránea
                            string errorMessage = ex.InnerException.InnerException.Message;
                            ModelState.AddModelError("", "Error de base de datos: " + errorMessage);
                        }
                        else
                        {
                            ModelState.AddModelError("", "Error al guardar en la base de datos.");
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        ModelState.AddModelError("", "Error inesperado: " + ex.Message);
                    }
                }
            }
            else
            {
                // Si el ModelState no es válido, devolver los detalles de los errores
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                ModelState.AddModelError("", "Por favor corrija los siguientes errores: " + string.Join(", ", errors));
            }

            return View(viewModel);
        }
    }
}