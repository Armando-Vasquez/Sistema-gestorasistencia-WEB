using GestorAsistencia.Models.materia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GestorAsistencia.Models.estudiante
{
	public class EstudianteViewModel
	{
        // Para seleccionar estudiante existente
        public string SelectedEstudianteCarnet { get; set; }
        public IEnumerable<SelectListItem> EstudiantesDisponibles { get; set; }

        // Para seleccionar sección de materia existente
        public string SelectedSeccionMateriaId { get; set; }
        public IEnumerable<SelectListItem> SeccionesDisponibles { get; set; }

        // Para el estudiante seleccionado/nuevo
        public estudiante Estudiante { get; set; } = new estudiante();

        // Para la nueva inscripción
        public seccionEstudiante NuevaInscripcion { get; set; } = new seccionEstudiante();

        // Para mostrar ciclos académicos (opcional, si quieres filtrar por ciclo)
        public IEnumerable<SelectListItem> CiclosAcademicos { get; set; }
    }
}