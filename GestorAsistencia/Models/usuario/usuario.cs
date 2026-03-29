using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations; // Añadido para atributos de validación
using System.ComponentModel.DataAnnotations.Schema; // Añadido para atributos de tabla
using System.ComponentModel; // Añadido para atributos de visualización
using System.Web.Mvc;
using GestorAsistencia.Models.materia; // Para SelectListItem

namespace GestorAsistencia.Models.usuario
{
    [Table("usuario")] // Especifica el nombre exacto de la tabla en la base de datos
    public class usuario
    {
        public usuario()
        {
            // Inicializar propiedades
            TiposUsuario = new List<SelectListItem>
        {
            new SelectListItem { Value = "A", Text = "Administrador" },
            new SelectListItem { Value = "D", Text = "Docente" }
        };

            TiposDocente = new List<SelectListItem>
        {
            new SelectListItem { Value = "TC", Text = "Tiempo Completo" },
            new SelectListItem { Value = "HC", Text = "Hora Clase" }
        };

            // Valores por defecto
            /*tipoUsuario = "A"*/;
            activo = true;
        }

        [Key] // Indica que este campo es la clave primaria
        [Required(ErrorMessage = "El ID de usuario es obligatorio")]
        [StringLength(12, MinimumLength = 3, ErrorMessage = "El ID debe tener entre 3 y 12 caracteres")]
        [DisplayName("ID Usuario")]
        public string idUsuario { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(150, ErrorMessage = "El nombre no puede exceder los 150 caracteres")]
        [DisplayName("Nombre")]
        public string nombre { get; set; }

        [Required(ErrorMessage = "El email es obligatorio")]
        [StringLength(100, ErrorMessage = "El email no puede exceder los 100 caracteres")]
        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido")]
        [DisplayName("Email")]
        public string email { get; set; }

        [Required(ErrorMessage = "El tipo de usuario es obligatorio")]
        [StringLength(1, ErrorMessage = "El tipo de usuario debe ser un solo carácter")]
        [DisplayName("Tipo de Usuario")]
        public string tipoUsuario { get; set; }

        [StringLength(2)]
        [DisplayName("Tipo de Docente")]
        public string tipoDocente { get; set; }

        [StringLength(128, MinimumLength = 6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
        [DataType(DataType.Password)]
        [DisplayName("Contraseña")]
        public string contrasena { get; set; }

        [Required]
        [DisplayName("Rol")]
        public int idRol { get; set; }

        [DisplayName("Último Acceso")]
        public DateTime? ultimoAcceso { get; set; }

        [DisplayName("Activo")]
        public bool activo { get; set; }

        // Propiedades para la vista (no mapeadas a la base de datos)
        [NotMapped]
        public List<SelectListItem> TiposUsuario { get; set; }

        [NotMapped]
        public List<SelectListItem> TiposDocente { get; set; }

        [NotMapped]
        public string TipoDocenteDescripcion
        {
            get
            {
                if (string.IsNullOrEmpty(tipoDocente))
                    return "-";

                switch (tipoDocente)
                {
                    case "TC":
                        return "Tiempo Completo";
                    case "HC":
                        return "Hora Clase";
                    default:
                        return tipoDocente;
                }
            }
        }

        [NotMapped]
        public string TipoUsuarioDescripcion
        {
            get
            {
                if (string.IsNullOrEmpty(tipoUsuario))
                    return "";

                switch (tipoUsuario)
                {
                    case "A":
                        return "Administrador";
                    case "D":
                        return "Docente";
                    default:
                        return tipoUsuario;
                }
            }
        }

        [NotMapped]
        public string activoDescripcion
        {
            get
            {
                // Si activo es true, retorna "Sí", si es false, retorna "No"
                return activo ? "Sí" : "No";
            }
        }

        // Relación con seccionDocente en lugar de seccionMateria directamente
        [InverseProperty("Usuario")]
        public virtual ICollection<seccionDocente> SeccionesDocente { get; set; }

        // Propiedad no mapeada para facilitar el acceso a las secciones
        [NotMapped]
        public virtual ICollection<seccionMateria> Secciones { get; set; }
    }
}