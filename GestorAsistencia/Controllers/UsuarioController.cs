using GestorAsistencia.Models.estudiante;
using GestorAsistencia.Models.usuario;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.Validation;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;

namespace GestorAsistencia.Controllers
{
    public class UsuarioController : Controller
    {
        // Método para encriptar la contraseña usando SHA256
        private static string Sha256Hash(string input)
        {
            // Crear un nuevo objeto SHA256 para calcular el hash
            using (SHA256 sha256 = SHA256.Create())
            {
                // Convertir la cadena de entrada en un arreglo de bytes y calcular el hash
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder builder = new StringBuilder();

                // Convertir cada byte en su representación hexadecimal
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }

                // Devolver el hash como una cadena hexadecimal
                return builder.ToString();
            }
        }

        // Contexto del usuario de la base de datos
        private usuarioContext db = new usuarioContext();

        // Mostramos la informacion en el index y agregaamos paginacion
        public ActionResult Index(int page = 1, int pageSize = 10)
        {
            using (var db = new usuarioContext())
            {
                // Obtenemos el total de registros para calcular la paginación
                var totalItems = db.usuarios.Count();
                int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

                // Asegurarse de que la página solicitada sea válida
                if (page < 1) page = 1;
                if (page > totalPages && totalPages > 0) page = totalPages;

                // Aplicamos Skip/Take para paginar los resultados (en memoria para evitar problemas con Include)
                var docentes = db.usuarios
                    .OrderBy(u => u.idUsuario) // Orden para que la paginación sea consistente
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                // Cargamos las secciones para cada docente de esta página
                foreach (var docente in docentes)
                {
                    // Obtenemos las secciones a través de la tabla de relación
                    var seccionIds = db.seccionDocentes
                        .Where(sd => sd.idDocente == docente.idUsuario)
                        .Select(sd => sd.idSeccionMateria)
                        .ToList();

                    // Cargamos las entidades de seccionMateria completas
                    docente.Secciones = db.seccionMaterias
                        .Where(sm => seccionIds.Contains(sm.idSeccionMateria))
                        .ToList();
                }

                // Enviamos la información de paginación a la vista
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;
                ViewBag.PageSize = pageSize;

                return View(docentes);
            }
        }

        // Mostrar el formulario para crear un nuevo usuario
        public ActionResult Create()
        {
            // Inicializar un nuevo usuario con valores predeterminados y listas para los dropdowns
            var nuevoUsuario = new usuario();
            return View(nuevoUsuario);
        }

        // Crear un nuevo usuario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "idUsuario,nombre,email,tipoUsuario,tipoDocente,contrasena,activo")] usuario usuario)
        {

            //Encriptación de contraseña al crear
            if (ModelState.IsValid)
            {
                usuario.contrasena = Sha256Hash(usuario.contrasena);

                if (usuario.tipoUsuario == "A")
                    usuario.idRol = 1;
                else if (usuario.tipoUsuario == "D")
                    usuario.idRol = 2;

                db.usuarios.Add(usuario);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            // Recargar las listas de tipos para los dropdowns
            usuario.TiposUsuario = new List<SelectListItem>
            {
                new SelectListItem { Value = "A", Text = "Administrador" },
                new SelectListItem { Value = "D", Text = "Docente" }
            };

            usuario.TiposDocente = new List<SelectListItem>
            {
                new SelectListItem { Value = "TC", Text = "Tiempo Completo" },
                new SelectListItem { Value = "HC", Text = "Hora Clase" }
            };

            // Si se seleccionó el tipo por defecto (valor vacío)
            if (usuario.tipoUsuario == "\0")
            {
                ModelState.AddModelError("tipoUsuario", "Debe seleccionar un tipo de usuario válido.");
                return View(usuario);
            }

            // Asignar valores según el tipo de usuario seleccionado
            if (usuario.tipoUsuario == "A")
            {
                usuario.tipoDocente = null;
                usuario.idRol = 1;  // Rol de administrador
            }
            else if (usuario.tipoUsuario == "D")
            {
                if (string.IsNullOrEmpty(usuario.tipoDocente))
                {
                    ModelState.AddModelError("tipoDocente", "Debe seleccionar el tipo de docente.");
                    return View(usuario);
                }
                usuario.idRol = 2;  // Rol de docente
            }

            // Establecer fecha de último acceso
            usuario.ultimoAcceso = null;

            // Validar el modelo antes de guardar
            if (ModelState.IsValid)
            {
                try
                {
                    db.usuarios.Add(usuario);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al guardar: " + ex.Message);
                }
            }

            return View(usuario);
        }

        // Mostrar el formulario para editar un usuario existente
        public ActionResult Edit(string id)
        {
            // Verificar si el ID es nulo o vacío
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            // Buscar el usuario en la base de datos
            usuario usuario = db.usuarios.Find(id);

            // Verificar si el usuario existe
            if (usuario == null)
            {
                return HttpNotFound();
            }

            // Inicializar las listas desplegables
            usuario.TiposUsuario = new List<SelectListItem>
            {
                new SelectListItem { Value = "A", Text = "Administrador", Selected = usuario.tipoUsuario == "A" },
                new SelectListItem { Value = "D", Text = "Docente", Selected = usuario.tipoUsuario == "D" }
            };

            usuario.TiposDocente = new List<SelectListItem>
            {
                new SelectListItem { Value = "TC", Text = "Tiempo Completo", Selected = usuario.tipoDocente == "TC" },
                new SelectListItem { Value = "HC", Text = "Hora Clase", Selected = usuario.tipoDocente == "HC" }
            };

            return View(usuario);
        }

        // Actualizar un usuario existente
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "idUsuario,nombre,email,tipoUsuario,tipoDocente,contrasena,activo")] usuario usuario)
        {
            // Obtener el usuario original de la base de datos
            var usuarioOriginal = db.usuarios.Find(usuario.idUsuario);

            // Verificar si el usuario original existe
            if (usuarioOriginal == null)
                return HttpNotFound();

            // Si la contraseña es vacía, mantener la contraseña original
            if (string.IsNullOrEmpty(usuario.contrasena))
            {
                usuario.contrasena = usuarioOriginal.contrasena;
            }
            else
            {
                usuario.contrasena = Sha256Hash(usuario.contrasena);
            }

            // Asignar otros campos que no vienen del formulario
            usuario.ultimoAcceso = usuarioOriginal.ultimoAcceso;

            // Asignar el rol según el tipo de usuario
            if (usuario.tipoUsuario == "A")
                usuario.idRol = 1;
            else if (usuario.tipoUsuario == "D")
                usuario.idRol = 2;

            // Validar el modelo antes de guardar
            if (ModelState.IsValid)
            {
                // Desvincular el usuario original y vincular el nuevo
                db.Entry(usuarioOriginal).State = EntityState.Detached;
                db.Entry(usuario).State = EntityState.Modified;

                // Validar el tipo de usuario y tipo de docente
                if (usuario.tipoUsuario == "D" && string.IsNullOrEmpty(usuario.tipoDocente))
                {
                    ModelState.AddModelError("tipoDocente", "Debe seleccionar el tipo de docente.");
                    // Recargar listas para los dropdowns aquí si es necesario
                    return View(usuario);
                }

                // Asignar el tipo de docente si es un docente
                if (usuario.tipoUsuario == "A")
                {
                    usuario.idRol = 1;
                    usuario.tipoDocente = null;
                }
                else if (usuario.tipoUsuario == "D")
                {
                    usuario.idRol = 2;
                }

                // Guardar los cambios en la base de datos
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            // Recargar listas para los dropdowns
            usuario.TiposUsuario = new List<SelectListItem>
            {
                new SelectListItem { Value = "A", Text = "Administrador", Selected = usuario.tipoUsuario == "A" },
                new SelectListItem { Value = "D", Text = "Docente", Selected = usuario.tipoUsuario == "D" }
            };
            usuario.TiposDocente = new List<SelectListItem>
            {
                new SelectListItem { Value = "TC", Text = "Tiempo Completo", Selected = usuario.tipoDocente == "TC" },
                new SelectListItem { Value = "HC", Text = "Hora Clase", Selected = usuario.tipoDocente == "HC" }
            };

            return View(usuario);
        }

        // Mostrar el formulario para crear una nueva inscripción de docente a sección
        public ActionResult CreateDocenteSeccion()
        {
            using (var db = new usuarioContext())
            {
                var seccionesAsignadas = db.seccionDocentes
                    .Select(ds => ds.idSeccionMateria)
                    .ToList();

                // Inicializar un nuevo objeto de vista para la inscripción
                var viewModel = new DocenteViewModel
                {
                    // Seleccionar un docente existente
                    DocentesDisponibles = db.usuarios
                        .Where(u => u.tipoUsuario == "D" && u.activo == true)
                        .Select(u => new SelectListItem
                        {
                            Value = u.idUsuario,
                            Text = u.nombre
                        })
                        .ToList(),
                    // Seleccionar una sección de materia existente y que no este seleccionada
                    SeccionesDisponibles = db.seccionMaterias
                        .Where(s => !seccionesAsignadas.Contains(s.idSeccionMateria))
                        .Select(s => new SelectListItem
                        {
                            Value = s.idSeccionMateria,
                            Text = s.idSeccionMateria
                        })
                        .ToList()
                };

                return View(viewModel);
            }
        }

        // Crear una nueva inscripción de docente a sección
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateDocenteSeccion(DocenteViewModel viewModel)
        {
            // Recargar los datos de los dropdowns para mantenerlos en caso de error
            viewModel.DocentesDisponibles = db.usuarios.Where(sd => sd.activo).Select(sd => new SelectListItem
            {
                Value = sd.idUsuario,
                Text = sd.idUsuario + " - " + sd.nombre,
                Selected = (sd.idUsuario == viewModel.SelectedDocenteId)
            }).ToList();

            viewModel.SeccionesDisponibles = db.seccionMaterias.Select(sm => new SelectListItem
            {
                Value = sm.idSeccionMateria,
                Text = sm.idSeccionMateria + " - " + sm.Materia.nombreMateria + " (" + sm.CicloAcademico.nombre + ")",
                Selected = (sm.idSeccionMateria == viewModel.SelectedSeccionMateriaId)
            }).ToList();

            // Validar que se haya seleccionado un docente
            if (string.IsNullOrEmpty(viewModel.SelectedDocenteId))
            {
                ModelState.AddModelError("SelectedDocenteId", "Debe seleccionar un docente");
            }
            else
            {
                // Asignar el idDpcente del docente seleccionado a la nueva inscripción
                viewModel.NuevaInscripcion.idDocente = viewModel.SelectedDocenteId;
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
            if (string.IsNullOrEmpty(viewModel.NuevaInscripcion.idDocenteSeccion))
            {
                ModelState.AddModelError("NuevaInscripcion.idDocenteSeccion", "El ID de inscripción es obligatorio");
            }
            else
            {
                // Verificar si ya existe una inscripción con el mismo ID
                bool idExistente = db.seccionDocentes.Any(se =>
                    se.idDocenteSeccion == viewModel.NuevaInscripcion.idDocenteSeccion);

                // Si existe, agregar un error al ModelState
                if (idExistente)
                {
                    ModelState.AddModelError("NuevaInscripcion.idDocenteSeccion", "Ya existe una inscripción con este ID");
                }
            }

            // Limpiar errores específicos del modelo que vamos a gestionar manualmente
            if (ModelState["NuevaInscripcion.idDocente"] != null)
                ModelState["NuevaInscripcion.idDocente"].Errors.Clear();

            if (ModelState["NuevaInscripcion.idSeccionMateria"] != null)
                ModelState["NuevaInscripcion.idSeccionMateria"].Errors.Clear();

            // Validar el modelo antes de guardar
            if (ModelState.IsValid)
            {
                // Iniciar una transacción para asegurar la atomicidad
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // Validar que el docente existe
                        var docenteExistente = db.usuarios.Find(viewModel.SelectedDocenteId);
                        if (docenteExistente == null)
                        {
                            ModelState.AddModelError("SelectedDocenteId", "El docente seleccionado no existe");
                            return View(viewModel);
                        }

                        // Validar que la sección existe
                        var seccionExistente = db.seccionMaterias.Find(viewModel.SelectedSeccionMateriaId);
                        if (seccionExistente == null)
                        {
                            ModelState.AddModelError("SelectedSeccionMateriaId", "La sección seleccionada no existe");
                            return View(viewModel);
                        }

                        // Verificar si ya existe una inscripción para el mismo docente y sección
                        bool inscripcionExistente = db.seccionDocentes.Any(sd =>
                            sd.idDocente == viewModel.SelectedDocenteId &&
                            sd.idSeccionMateria == viewModel.SelectedSeccionMateriaId);

                        // Si existe, agregar un error al ModelState
                        if (inscripcionExistente)
                        {
                            ModelState.AddModelError("", "El docente ya está inscrito en esta sección");
                            return View(viewModel);
                        }

                        // Crear una nueva instancia de seccionDocente con los valores correctos
                        seccionDocente nuevaInscripcion = new seccionDocente
                        {
                            idDocenteSeccion = viewModel.NuevaInscripcion.idDocenteSeccion,
                            idDocente = viewModel.SelectedDocenteId,
                            idSeccionMateria = viewModel.SelectedSeccionMateriaId
                        };

                        // Agregar la nueva inscripción
                        db.seccionDocentes.Add(nuevaInscripcion);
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