using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel;
using System.Web.Mvc; // Para SelectListItem

namespace GestorAsistencia.Models.materia
{
	[Table("seccionMateria")]
	public class seccionMateria
	{
        public seccionMateria()
        {
            horarios = new List<SelectListItem>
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

        [Key]
        [Required(ErrorMessage = "El ID de la sección es obligatorio")]
        [StringLength(20,MinimumLength = 6, ErrorMessage = "El ID de la seccion debe tener al menos 6 caracteres")]
        [DisplayName("ID Sección")]
        public string idSeccionMateria { get; set; }

        [Required(ErrorMessage = "La materia es obligatoria")]
        [StringLength(15, MinimumLength = 6, ErrorMessage = "El ID de la materia debe tener al menos 6 caracteres")]
        [DisplayName("Materia")]
        public string idMateria { get; set; }

        [Required(ErrorMessage = "El ciclo académico es obligatorio")]
        [DisplayName("Ciclo Académico")]
        public int idCiclo { get; set; }

        [Required(ErrorMessage = "El horario es obligatorio")]
        [StringLength(50, ErrorMessage = "El horario no puede exceder los 50 caracteres")]
        [DisplayName("Horario")]
        public string horario { get; set; }

        [Required(ErrorMessage = "El aula es obligatoria")]
        [StringLength(10, ErrorMessage = "El aula no puede exceder los 10 caracteres")]
        [DisplayName("Aula")]
        public string aula { get; set; }

        // Propiedad de navegación para la relación con materia
        [ForeignKey("idMateria")]
        public virtual materia Materia { get; set; }

        // Propiedad de navegación para la relación con cicloAcademico
        // Asumiendo que tienes un modelo para cicloAcademico
        [ForeignKey("idCiclo")]
        public virtual cicloAcademico CicloAcademico { get; set; }

        [NotMapped]
        public List<SelectListItem> horarios { get; set; }
    }
}