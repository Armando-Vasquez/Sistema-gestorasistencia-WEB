using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace GestorAsistencia.Models.materia
{
    [Table("cicloAcademico")]
    public class cicloAcademico
    {
        [Key]
        [Required(ErrorMessage = "El ID del ciclo es obligatorio")]
        [DisplayName("ID Ciclo")]
        public int idCiclo { get; set; }

        [Required(ErrorMessage = "El nombre del ciclo es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder los 50 caracteres")]
        [DisplayName("Nombre del Ciclo")]
        public string nombre { get; set; }

        [DisplayName("Fecha de Inicio")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [DataType(DataType.Date)]
        public DateTime fechaInicio { get; set; }

        [DisplayName("Fecha de Fin")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [DataType(DataType.Date)]
        public DateTime fechaFin { get; set; }

        [DisplayName("Estado")]
        public bool activo { get; set; }

        // Navegación inversa - colección de secciones
        public virtual ICollection<seccionMateria> Secciones { get; set; }

        public cicloAcademico()
        {
            Secciones = new HashSet<seccionMateria>();
        }
    }
}