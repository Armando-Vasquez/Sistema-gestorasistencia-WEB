using GestorAsistencia.Models.estudiante;
using GestorAsistencia.Models.materia;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using static System.Collections.Specialized.BitVector32;

namespace GestorAsistencia.Controllers
{
    public class MateriaController : Controller
    {
        private materiaContext db = new materiaContext();

        // ActionResult para la vista de índice y paginación
        public ActionResult Index(int page = 1, int pageSize = 10)
        {
            // Validar el número de página
            using (var db = new materiaContext())
            {
                var totalItems = db.materias.Count();
                var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

                // linq para mostrar los datos de las materias y colocarle paginacion
                var materias = db.materias
                                 .OrderBy(m => m.idMateria) // Asegura orden
                                 .Skip((page - 1) * pageSize)
                                 .Take(pageSize)
                                 .Include(m => m.Secciones)
                                 .ToList();

                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;

                return View(materias);
            }
        }

        // ActionResult para mostrar los detalles del create de una materia
        public ActionResult Create()
        {
            // Inicializar una nueva con valores predeterminados y listas para los dropdowns
            var nuevaMateria = new materia();
            return View(nuevaMateria);
        }

        // ActionResult para guardar una nueva materia
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "idMateria,nombreMateria")] materia materia)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.materias.Add(materia);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al guardar: " + ex.Message);
                }
            }

            return View(materia);
        }

        // ActionResult para mostrar los detalles del edit de una materia
        public ActionResult Edit(string id)
        {
            // 
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Imprimir el ID para depuración
            System.Diagnostics.Debug.WriteLine("ID recibido: " + id);

            // Buscar primero por ID de sección
            var seccion = db.seccionesMateria.Find(id);

            // Si no se encuentra la sección, buscar por ID de materia
            if (seccion == null)
            {
                // Si no es una sección, verifiquemos si es una materia
                var materia = db.materias.Find(id);
                if (materia == null)
                {
                    return HttpNotFound("No se encontró la materia o sección con ID: " + id);
                }

                // Si es una materia, busquemos su primera sección
                seccion = db.seccionesMateria.FirstOrDefault(s => s.idMateria == id);
                if (seccion == null)
                {
                    // Si no tiene secciones, mostrar un mensaje de error apropiado
                    ModelState.AddModelError("", "La materia no tiene secciones asociadas");
                    return RedirectToAction("Index");
                }
            }

            // Obtener la materia relacionada (carga explícita para evitar problemas de tracking)
            var materiaId = seccion.idMateria;
            var materiaRelacionada = db.materias.Find(materiaId);

            // Verificar si la materia relacionada existe
            if (materiaRelacionada == null)
            {
                return HttpNotFound("No se encontró la materia relacionada");
            }

            // Asegurarse de que todas las propiedades tengan un valor
            if (string.IsNullOrEmpty(seccion.horario))
                seccion.horario = "-";
            if (string.IsNullOrEmpty(seccion.aula))
                seccion.aula = "-";

            // Cargar las listas desplegables para la vista
            var viewModel = new MateriaViewModel
            {
                Materia = materiaRelacionada,
                SelectedMateriaId = materiaRelacionada.idMateria,
                NuevaSeccion = seccion,

                // Cargar las listas desplegables
                MateriasDisponibles = db.materias.Select(m => new SelectListItem
                {
                    Value = m.idMateria,
                    Text = m.idMateria + " - " + m.nombreMateria,
                    Selected = m.idMateria == materiaRelacionada.idMateria
                }).ToList(),

                CiclosAcademicos = db.ciclosAcademicos.Select(c => new SelectListItem
                {
                    Value = c.idCiclo.ToString(),
                    Text = c.nombre,
                    Selected = c.idCiclo == seccion.idCiclo
                }).ToList()
            };

            // Cargar la lista de horarios y marcar el seleccionado
            var horarioActual = seccion.horario;
            foreach (var item in viewModel.NuevaSeccion.horarios)
            {
                item.Selected = (item.Value == horarioActual);
            }

            // Verificar que el modelo esté completo
            System.Diagnostics.Debug.WriteLine("Modelo preparado para edición:");
            System.Diagnostics.Debug.WriteLine("Materia ID: " + viewModel.Materia?.idMateria);
            System.Diagnostics.Debug.WriteLine("Materia Nombre: " + viewModel.Materia?.nombreMateria);
            System.Diagnostics.Debug.WriteLine("Sección ID: " + viewModel.NuevaSeccion?.idSeccionMateria);
            System.Diagnostics.Debug.WriteLine("Ciclo: " + viewModel.NuevaSeccion?.idCiclo);
            System.Diagnostics.Debug.WriteLine("Horario: " + viewModel.NuevaSeccion?.horario);
            System.Diagnostics.Debug.WriteLine("Aula: " + viewModel.NuevaSeccion?.aula);

            return View(viewModel);
        }

        // ActionResult para guardar los cambios de una materia
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(MateriaViewModel viewModel)
        {
            // Recuperar la sección existente desde la base de datos
            var seccionExistente = db.seccionesMateria.Find(viewModel.NuevaSeccion.idSeccionMateria);
            if (seccionExistente == null)
            {
                return HttpNotFound();
            }

            // Mantener los campos que no deben cambiar
            viewModel.NuevaSeccion.idMateria = seccionExistente.idMateria;

            // Recargar datos necesarios para la vista en caso de error
            viewModel.CiclosAcademicos = db.ciclosAcademicos
                .Select(c => new SelectListItem
                {
                    Value = c.idCiclo.ToString(),
                    Text = c.nombre,
                    Selected = c.idCiclo == viewModel.NuevaSeccion.idCiclo
                }).ToList();

            viewModel.MateriasDisponibles = db.materias
                .Select(m => new SelectListItem
                {
                    Value = m.idMateria,
                    Text = m.idMateria + " - " + m.nombreMateria,
                    Selected = m.idMateria == seccionExistente.idMateria
                }).ToList();

            // Recuperar la materia relacionada
            viewModel.Materia = db.materias.Find(seccionExistente.idMateria);
            viewModel.SelectedMateriaId = seccionExistente.idMateria;

            if (ModelState.IsValid)
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // Actualizar sólo los campos permitidos
                        seccionExistente.idCiclo = viewModel.NuevaSeccion.idCiclo;
                        seccionExistente.horario = viewModel.NuevaSeccion.horario;
                        seccionExistente.aula = viewModel.NuevaSeccion.aula;

                        // Verificar que el ciclo existe
                        var cicloExistente = db.ciclosAcademicos.Find(viewModel.NuevaSeccion.idCiclo);
                        if (cicloExistente == null)
                        {
                            ModelState.AddModelError("NuevaSeccion.idCiclo", "El ciclo académico no existe");
                            return View(viewModel);
                        }

                        // Guardar los cambios
                        db.Entry(seccionExistente).State = EntityState.Modified;
                        db.SaveChanges();
                        transaction.Commit();

                        return RedirectToAction("Index");
                    }
                    catch (DbEntityValidationException ex)
                    {
                        transaction.Rollback();
                        foreach (var validationErrors in ex.EntityValidationErrors)
                        {
                            foreach (var validationError in validationErrors.ValidationErrors)
                            {
                                ModelState.AddModelError(validationError.PropertyName, validationError.ErrorMessage);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        ModelState.AddModelError("", "Error al guardar: " + ex.Message);
                    }
                }
               
            }

            return View(viewModel);
        }

        // ActionResult para mostrar la vista de crear una nueva sección
        public ActionResult CreateSeccion()
        {
            // Cargar las listas desplegables para la vista
            var viewModel = new MateriaViewModel
            {
                MateriasDisponibles = db.materias.Select(m => new SelectListItem
                {
                    Value = m.idMateria,
                    Text = m.idMateria + " - " + m.nombreMateria // Mostrar código + nombre para mejor identificación
                }).ToList(),

                CiclosAcademicos = db.ciclosAcademicos.Select(c => new SelectListItem
                {
                    Value = c.idCiclo.ToString(),
                    Text = c.nombre
                }).ToList()
            };

            return View(viewModel);
        }

        // ActionResult para guardar una nueva sección
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateSeccion(MateriaViewModel viewModel)
        {
            // Recargar los datos del dropdown para mantenerlos en caso de error
            viewModel.MateriasDisponibles = db.materias.Select(m => new SelectListItem
            {
                Value = m.idMateria,
                Text = m.idMateria + " - " + m.nombreMateria,
                Selected = (m.idMateria == viewModel.SelectedMateriaId)
            }).ToList();

            viewModel.CiclosAcademicos = db.ciclosAcademicos.Select(c => new SelectListItem
            {
                Value = c.idCiclo.ToString(),
                Text = c.nombre,
                Selected = (c.idCiclo == viewModel.NuevaSeccion.idCiclo)
            }).ToList();

            // Recargar la lista de horarios y marcar el seleccionado
            foreach (var item in viewModel.NuevaSeccion.horarios)
            {
                item.Selected = (item.Value == viewModel.NuevaSeccion.horario);
            }

            // Validar que se haya seleccionado una materia
            if (string.IsNullOrEmpty(viewModel.SelectedMateriaId))
            {
                ModelState.AddModelError("SelectedMateriaId", "Debe seleccionar una materia");
            }
            else
            {
                // Asignar el ID de la materia seleccionada a la nueva sección
                viewModel.NuevaSeccion.idMateria = viewModel.SelectedMateriaId;
            }

            if (ModelState.IsValid)
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // Validar que la materia existe
                        var materiaExistente = db.materias.Find(viewModel.SelectedMateriaId);
                        if (materiaExistente == null)
                        {
                            ModelState.AddModelError("SelectedMateriaId", "La materia seleccionada no existe");
                            return View(viewModel);
                        }

                        // Validar que el ciclo existe
                        var cicloExistente = db.ciclosAcademicos.Find(viewModel.NuevaSeccion.idCiclo);
                        if (cicloExistente == null)
                        {
                            ModelState.AddModelError("NuevaSeccion.idCiclo", "El ciclo académico no existe");
                            return View(viewModel);
                        }

                        // Verificar si ya existe una sección con la misma combinación
                        bool seccionExistente = db.seccionesMateria.Any(s =>
                            s.idMateria == viewModel.SelectedMateriaId &&
                            s.idCiclo == viewModel.NuevaSeccion.idCiclo &&
                            s.idSeccionMateria == viewModel.NuevaSeccion.idSeccionMateria);

                        if (seccionExistente)
                        {
                            TempData["Error"] = "Ya existe una sección con la misma combinación de materia, ciclo y sección";
                            return View(viewModel);
                        }

                        // Asignar relaciones
                        viewModel.NuevaSeccion.Materia = materiaExistente;
                        viewModel.NuevaSeccion.CicloAcademico = cicloExistente;

                        // Agregar la nueva sección
                        db.seccionesMateria.Add(viewModel.NuevaSeccion);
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
                                if (!propertyName.StartsWith("NuevaSeccion."))
                                    propertyName = "NuevaSeccion." + propertyName;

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