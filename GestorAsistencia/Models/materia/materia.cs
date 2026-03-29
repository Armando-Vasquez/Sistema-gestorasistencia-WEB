using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace GestorAsistencia.Models.materia
{
    [Table("materia")] // Especifica el nombre exacto de la tabla en la base de datos
    public class materia
	{
        [Key] // Indica que este campo es la clave primaria
        [Required(ErrorMessage = "El id de la materia es obligatorio")]
        [StringLength(15, MinimumLength = 6, ErrorMessage = "El ID de la materia debe tener al menos 6 caracteres")]
        [DisplayName("ID Materia")] 
        public string idMateria { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder los 50 caracteres")]
        [DisplayName("Materia")]
        public string nombreMateria { get; set; }

        // Colección de secciones de esta materia
        public virtual ICollection<seccionMateria> Secciones { get; set; }

        // Constructor para inicializar la colección
        public materia()
        {
            Secciones = new HashSet<seccionMateria>();
        }
    }
}