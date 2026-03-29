using GestorAsistencia.Models.estudiante;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GestorAsistencia.Models.usuario
{
	public class DocenteViewModel
	{
        // Para seleccionar docente existente
        public string SelectedDocenteId { get; set; }
        public IEnumerable<SelectListItem> DocentesDisponibles { get; set; }

        // Para seleccionar sección de materia existente
        public string SelectedSeccionMateriaId { get; set; }
        public IEnumerable<SelectListItem> SeccionesDisponibles { get; set; }

        // Para el docente seleccionado/nuevo
        public usuario Usuario { get; set; } = new usuario();

        // Para la nueva inscripción
        public seccionDocente NuevaInscripcion { get; set; } = new seccionDocente();

        // Para mostrar ciclos académicos (opcional, si quieres filtrar por ciclo)
        public IEnumerable<SelectListItem> CiclosAcademicos { get; set; }
    }
}