using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace GestorAsistencia.Models.materia
{
	public class MateriaViewModel
	{
        // Para seleccionar materia existente
        public string SelectedMateriaId { get; set; }
        public IEnumerable<SelectListItem> MateriasDisponibles { get; set; }

        // Para la materia seleccionada/nueva
        public materia Materia { get; set; } = new materia();

        // Datos de la nueva sección
        public seccionMateria NuevaSeccion { get; set; } = new seccionMateria();

        // Secciones existentes (para edición)
        public List<seccionMateria> Secciones { get; set; } = new List<seccionMateria>();

        // Para dropdown de ciclos
        public IEnumerable<SelectListItem> CiclosAcademicos { get; set; }

        public MateriaViewModel()
        {

            NuevaSeccion.horarios = new List<SelectListItem>
            {
                new SelectListItem {Value = "6:30am - 8:00am", Text = "6:30am - 8:00am"},
                new SelectListItem {Value = "8:00am - 9:30am", Text = "8:00am - 9:30am"},
                new SelectListItem {Value = "9:45am - 11:15am", Text = "9:45am - 11:15am"},
                new SelectListItem {Value = "1:00pm - 2:30pm", Text = "1:00pm - 2:30pm"},
                new SelectListItem {Value = "3:00pm - 4:30pm", Text = "3:00pm - 4:30pm"},
                new SelectListItem {Value = "4:45pm - 6:15pm", Text = "4:45pm - 6:15pm"},
                new SelectListItem {Value = "6:45pm - 8:15pm", Text = "6:45pm - 8:15pm"}
            };
        }
    }
}