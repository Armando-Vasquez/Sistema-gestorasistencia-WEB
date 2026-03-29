using GestorAsistencia.Models;
using GestorAsistencia.Models.asistencia;
using GestorAsistencia.Models.Auth;
using GestorAsistencia.Models.estudiante;
using GestorAsistencia.Models.materia;
using GestorAsistencia.Models.usuario;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GestorAsistencia.Controllers
{
    public class AsistenciaController : Controller
    {
        // Contextos de datos a utilizar
        private asistenciaContext db = new asistenciaContext();
        private materiaContext dbMateria = new materiaContext();
        private estudianteContext dbEstudiante = new estudianteContext();
        private usuarioContext dbUsuario = new usuarioContext();

        public ActionResult Index(string filtro = null, int? idCiclo = null)
        {
            // Obtenemos el ID del docente actual
            string idDocente = GetCurrentDocenteId();

            if (string.IsNullOrEmpty(idDocente) || idDocente == "1") // Si es el valor por defecto
            {
                ViewBag.Mensaje = "No se ha iniciado sesión como docente o no se encontró el ID del docente.";
                return View(new materiaViewModel());
            }

            // Obtenemos las secciones asignadas a este docente
            var seccionesDocenteIds = db.SeccionDocente
                .Where(sd => sd.idDocente == idDocente)
                .Select(sd => sd.idSeccionMateria)
                .ToList();

            // Creamos un mensaje si no hay secciones asignadas
            if (!seccionesDocenteIds.Any())
            {
                ViewBag.Mensaje = "El docente no tiene secciones asignadas.";
                return View(new materiaViewModel());
            }

            // Consulta para obtener materias con sus secciones filtradas por el docente
            var query = dbMateria.materias
                .Include(m => m.Secciones)
                .Where(m => m.Secciones.Any(s => seccionesDocenteIds.Contains(s.idSeccionMateria)));

            // Aplicamos filtro si existe
            if (!string.IsNullOrEmpty(filtro))
            {
                query = query.Where(m => m.nombreMateria.Contains(filtro));
            }

            // Filtrar por ciclo académico si se especifica
            if (idCiclo.HasValue)
            {
                query = query.Where(m => m.Secciones.Any(s => s.idCiclo == idCiclo.Value));
            }

            var materias = query.ToList();

            // Filtramos las secciones para mostrar solo las asignadas al docente
            foreach (var materia in materias)
            {
                // Mantenemos las secciones asignadas a este docente
                materia.Secciones = materia.Secciones
                    .Where(s => seccionesDocenteIds.Contains(s.idSeccionMateria))
                    .ToList();
            }

            // Preparamos el ViewModel
            var viewModel = new materiaViewModel
            {
                Materias = materias,
                Filtro = filtro,
                FiltroCicloId = idCiclo
            };

            return View(viewModel);
        }

        // ActionResult para ver los estudiantes de una sección específica
        public ActionResult ListaEstudiantes(string id)
        {
            // Validamos que tengamos un ID de sección
            if (string.IsNullOrEmpty(id))
            {
                ViewBag.Mensaje = "No se especificó una sección.";
                return RedirectToAction("Index");
            }

            // Obtenemos el ID del docente actual
            string idDocente = GetCurrentDocenteId();

            // Verificamos que el ID del docente no sea nulo o vacío
            if (string.IsNullOrEmpty(idDocente))
            {
                ViewBag.Mensaje = "No se ha iniciado sesión como docente.";
                return RedirectToAction("Index");
            }

            // Verificamos que el docente esté asignado a esta sección
            var seccionDocente = db.SeccionDocente
                .FirstOrDefault(sd => sd.idSeccionMateria == id && sd.idDocente == idDocente);

            // Si el docente no está asignado a la sección, redirigimos
            if (seccionDocente == null)
            {
                ViewBag.Mensaje = "No tiene acceso a esta sección.";
                return RedirectToAction("Index");
            }

            // Obtenemos la información de la sección
            var seccion = dbMateria.seccionesMateria
                .Include(s => s.Materia)
                .FirstOrDefault(s => s.idSeccionMateria == id);

            // Si la sección no existe, redirigimos
            if (seccion == null)
            {
                ViewBag.Mensaje = "La sección no existe.";
                return RedirectToAction("Index");
            }

            // Obtenemos los estudiantes de esta sección
            var estudiantesSeccion = db.seccionEstudiante
                .Where(se => se.idSeccionMateria == id)
                .ToList();

            // Creamos la lista de estudiantes para el ViewModel
            var estudiantesVM = new List<EstudianteAsistenciaViewModel>();

            foreach (var estudianteSeccion in estudiantesSeccion)
            {
                // Obtenemos información adicional del estudiante si es necesario
                var estudiante = dbEstudiante.estudiantes
                    .FirstOrDefault(e => e.carnet == estudianteSeccion.carnet);

                var estudianteVM = new EstudianteAsistenciaViewModel
                {
                    IdEstudianteSeccion = estudianteSeccion.carnet,
                    NombreEstudiante = estudiante?.nombre ?? $"Estudiante {estudianteSeccion.carnet}",
                    SeccionCodigo = id,
                    Asistencia = false, // Por defecto
                    Comentario = "",
                    IdSeccionMateria = id,
                    IdDocenteSeccion = seccionDocente.idDocenteSeccion // Usar el ID correcto
                };

                estudiantesVM.Add(estudianteVM);
            }

            // Creamos el ViewModel para la vista
            var viewModel = new SeccionEstudiantesViewModel
            {
                IdSeccion = id,
                IdSeccionMateria = id,
                NombreMateria = seccion.Materia.nombreMateria,
                SeccionCodigo = id,
                Horario = seccion.horario,
                Fecha = DateTime.Today,
                Estudiantes = estudiantesVM
            };

            return View(viewModel);
        }

        // Obtenemos el historial de asistencia para una sección específica
        public ActionResult HistorialAsistencia(string id)
        {
            // Validamos que tengamos un ID de sección
            if (string.IsNullOrEmpty(id))
            {
                ViewBag.Mensaje = "No se especificó una sección.";
                return RedirectToAction("Index");
            }

            // Obtenemos el ID del docente actual
            string idDocente = GetCurrentDocenteId();

            if (string.IsNullOrEmpty(idDocente))
            {
                ViewBag.Mensaje = "No se ha iniciado sesión como docente.";
                return RedirectToAction("Index");
            }

            // Verificamos que el docente esté asignado a esta sección
            var seccionDocente = db.SeccionDocente
                .FirstOrDefault(sd => sd.idSeccionMateria == id && sd.idDocente == idDocente);

            // Si el docente no está asignado a la sección, redirigimos
            if (seccionDocente == null)
            {
                ViewBag.Mensaje = "No tiene acceso a esta sección.";
                return RedirectToAction("Index");
            }

            // Obtener los registros de asistencia
            var registros = db.asistencias
                .Where(r => r.idSeccionMateria == id)
                .OrderByDescending(r => r.fechaRegistro)
                .ToList();

            // Obtener información de la sección y materia
            var seccion = dbMateria.seccionesMateria
                .Include(s => s.Materia)
                .FirstOrDefault(s => s.idSeccionMateria == id);

            // Si la sección no existe, redirigimos
            if (seccion == null)
            {
                ViewBag.Mensaje = "La sección no existe.";
                return RedirectToAction("Index");
            }

            // Creamos el ViewModel para el historial de asistencia
            var historialVM = new HistorialAsistenciaViewModel
            {
                CodigoSeccion = id,
                NombreMateria = seccion.Materia.nombreMateria,
                NombreDocente = ObtenerNombreDocente(idDocente), // Método auxiliar
                RegistrosAsistencia = registros
                .OrderBy(r => r.fechaRegistro)
                .Select(r => new AsistenciaHistoricoViewModel
                {
                    NombreAlumno = ObtenerNombreEstudiante(r.SeccionEstudiante?.carnet),
                    Materia = seccion.Materia.nombreMateria,
                    FechaRegistro = (DateTime)r.fechaRegistro,
                    Asistio = r.Asistencia,
                    Comentario = r.comentario
                }).ToList()
            };

            return View(historialVM);
        }

        // ActionResult para tomar asistencia
        public ActionResult TomarAsistencia(string idSeccionMateria)
        {
            // Validamos que tengamos un ID de sección
            var seccion = dbMateria.seccionesMateria
                .Include(s => s.Materia)
                .FirstOrDefault(s => s.idSeccionMateria == idSeccionMateria);

            // Si la sección no existe, redirigimos
            if (seccion == null) return HttpNotFound();

            var estudiantes = dbEstudiante.seccionEstudiantes
                .Where(es => es.idSeccionMateria == idSeccionMateria)
                .Include(es => es.Estudiante)
                .ToList();

            // Creamos el ViewModel para la vista de tomar asistencia
            var model = new SeccionEstudiantesViewModel
            {
                IdSeccion = seccion.idSeccionMateria,
                NombreMateria = seccion.Materia.nombreMateria,
                SeccionCodigo = seccion.idSeccionMateria,
                Horario = seccion.horario,
                IdSeccionMateria = seccion.idSeccionMateria,
                Fecha = DateTime.Today,
                Estudiantes = estudiantes.Select(es => new EstudianteAsistenciaViewModel
                {
                    IdEstudianteSeccion = es.idEstudianteSeccion,
                    NombreEstudiante = es.Estudiante.nombre,
                    SeccionCodigo = seccion.idSeccionMateria
                }).ToList()
            };

            return View(model);
        }

        // ActionResult para guardar la asistencia
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GuardarAsistencia(SeccionEstudiantesViewModel model)
        {
            try
            {
                // Obtenemos el ID del docente desde la sesión
                string idDocente = Session["idDocente"]?.ToString();
                if (string.IsNullOrEmpty(idDocente))
                {
                    TempData["Error"] = "No se pudo identificar al docente actual. Por favor, inicie sesión nuevamente.";
                    return RedirectToAction("Index");
                }

                // Obtenemos el ID del usuario desde la sesión (no buscar en BD)
                string idUsuario = Session["idUsuario"]?.ToString();
                if (string.IsNullOrEmpty(idUsuario))
                {
                    TempData["Error"] = "Sesión expirada. Por favor, inicie sesión nuevamente.";
                    return RedirectToAction("Index", "Auth");
                }

                // Verificamos que el docente tenga acceso a esta sección
                var docenteSeccion = db.SeccionDocente
                    .FirstOrDefault(sd => sd.idSeccionMateria == model.IdSeccionMateria && sd.idDocente == idDocente);

                // Si el docente no está asignado a la sección, redirigimos
                if (docenteSeccion == null)
                {
                    TempData["Error"] = "No tiene permisos para registrar asistencia en esta sección.";
                    return RedirectToAction("Index");
                }

                // Verificamos si ya existe asistencia para esta fecha
                DateTime fechaAsistencia = model.Fecha.Date;
                bool yaExisteAsistencia = db.asistencias.Any(a =>
                    a.idSeccionMateria == model.IdSeccionMateria &&
                    a.fechaRegistro.HasValue &&
                    DbFunctions.TruncateTime(a.fechaRegistro) == fechaAsistencia);

                // Si ya existe asistencia para esta fecha, redirigimos y mostramos un mensaje
                if (yaExisteAsistencia)
                {
                    TempData["Error"] = "Ya existe un registro de asistencia para esta fecha.";
                    return RedirectToAction("TomarAsistencia", new { idSeccionMateria = model.IdSeccionMateria });
                }

                // Guardamos la asistencia para cada estudiante
                foreach (var estudiante in model.Estudiantes)
                {
                    var nuevaAsistencia = new asistencia
                    {
                        idSeccionMateria = model.IdSeccionMateria,
                        idEstudianteSeccion = estudiante.IdEstudianteSeccion,
                        idDocenteSeccion = docenteSeccion.idDocenteSeccion,
                        Asistencia = estudiante.Asistencia,
                        comentario = string.IsNullOrEmpty(estudiante.Comentario) ? null : estudiante.Comentario,
                        usuarioRegistro = idUsuario,
                        fechaRegistro = DateTime.Now
                    };

                    db.asistencias.Add(nuevaAsistencia);
                }

                // Guardamos los cambios en la base de datos
                db.SaveChanges();
                TempData["Mensaje"] = "Asistencia registrada correctamente.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al guardar la asistencia: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"Error en GuardarAsistencia: {ex.Message}");
                return RedirectToAction("TomarAsistencia", new { idSeccionMateria = model?.IdSeccionMateria });
            }
        }

        // ActionResult para exportar el historial de asistencia
        public ActionResult ExportarHistorial(string id, string formato = "PDF")
        {
            // Obtenemos datos
            var registros = ObtenerHistorialAsistencia(id); 

            if (registros == null || !registros.Any())
            {
                TempData["Error"] = "No se encontraron registros de asistencia para exportar.";
                return RedirectToAction("HistorialAsistencia", new { id });
            }

            // Configurar el Reporte
            LocalReport report = new LocalReport();
            string path = Server.MapPath("~/Reportes/HistorialAsistencia.rdlc");
            report.ReportPath = path;

            // Establecemos el DataSource
            ReportDataSource rds = new ReportDataSource("HistorialDataSet", registros);
            report.DataSources.Clear();
            report.DataSources.Add(rds);

            // Renderizamos el archivo
            string mimeType;
            string encoding;
            string fileNameExtension;
            string[] streams;
            Warning[] warnings;

            // Renderizamos el reporte
            try
            {
                byte[] renderedBytes = report.Render(
                    formato, null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings
                );

                return File(renderedBytes, mimeType, $"HistorialAsistencia_{id}.{fileNameExtension}");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al generar el reporte: " + ex.Message;
                return RedirectToAction("HistorialAsistencia", new { id });
            }
        }

        // Método auxiliar para obtener el historial de asistencia
        private List<ReporteAsistenciaViewModel> ObtenerHistorialAsistencia(string id)
        {
            var idDocente = GetCurrentDocenteId();

            var seccion = dbMateria.seccionesMateria
                .Include(s => s.Materia)
                .FirstOrDefault(s => s.idSeccionMateria == id);

            if (seccion == null) return new List<ReporteAsistenciaViewModel>();

            var registros = db.asistencias
                .Where(r => r.idSeccionMateria == id)
                .OrderBy(r => r.fechaRegistro)
                .ToList();

            var lista = registros.Select(r => new ReporteAsistenciaViewModel
            {
                Nombre = ObtenerNombreEstudiante(r.SeccionEstudiante?.carnet),
                Materia = seccion.Materia.nombreMateria,
                Aula = seccion.aula ?? "No especificada", // Asegúrate de que la sección tenga este campo
                Fecha = (DateTime)r.fechaRegistro,
                Asistio = r.Asistencia ,
                Comentario = r.comentario ?? ""
            }).ToList();

            return lista;
        }

        // Métodos auxiliares para obtener nombres desde otros contextos
        private string ObtenerNombreDocente(string idDocente)
        {
            var docente = dbUsuario.usuarios.FirstOrDefault(d => d.idUsuario == idDocente);
            return docente != null ? $"{docente.nombre}" : "Docente no encontrado";
        }

        private string ObtenerNombreEstudiante(string carnet)
        {
            var estudiante = dbEstudiante.estudiantes.FirstOrDefault(e => e.carnet == carnet);
            return estudiante != null ? estudiante.nombre : $"Estudiante {carnet}";
        }

        // Método auxiliar para obtener el ID del docente desde la sesión
        private string GetCurrentDocenteId()
        {
            return Session["idDocente"]?.ToString();
        }

        // Metodo para imprimir en la ventana de salida de VS sobre la sesion actual
        private void LogSessionInfo()
        {
            System.Diagnostics.Debug.WriteLine("=== SESSION INFO ===");
            System.Diagnostics.Debug.WriteLine($"idUsuario: {Session["idUsuario"]}");
            System.Diagnostics.Debug.WriteLine($"idDocente: {Session["idDocente"]}");
            System.Diagnostics.Debug.WriteLine($"nombreUsuario: {Session["nombreUsuario"]}");
            System.Diagnostics.Debug.WriteLine($"idRol: {Session["idRol"]}");
        }

        // cierra las conexiones de la base de datos
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}