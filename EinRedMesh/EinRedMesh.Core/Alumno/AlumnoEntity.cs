
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ein.Entidades
{
    [Table("Alumno")]
    public class AlumnoEntity
    {
        [Key]
        public int Id { get; set; }

        [StringLength(8), Required]
        public string NumeroCuenta { get; set; } = string.Empty;

        [StringLength(30), Required]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(30), Required]
        public string ApellidoPaterno { get; set; } = string.Empty;

        [StringLength(30)]
        public string ApellidoMaterno { get; set; } = string.Empty;

        [Required]
        public DateOnly FechaNacimiento { get; set; }

        [Required]
        public SexoEnum Sexo { get; set; }

        [Required]
        public int IdGrupo { get; set; }

        [Required]
        public bool EstaActivo { get; set; }

        [ForeignKey("IdGrupo")]
        public virtual GrupoEntity Grupo { get; set; }
    }
}