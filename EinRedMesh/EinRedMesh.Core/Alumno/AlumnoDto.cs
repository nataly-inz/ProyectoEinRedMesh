using Ein.Entidades;
using System.ComponentModel.DataAnnotations;

namespace Ein.Dtos
{
    public class AlumnoSetDto
    {
        [Required]
        [StringLength(8)]
        public string NumeroCuenta { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string ApellidoPaterno { get; set; } = string.Empty;

        [StringLength(30)]
        public string ApellidoMaterno { get; set; } = string.Empty;

        [Required]
        public DateOnly FechaNacimiento { get; set; }

        [Required]
        public SexoEnum Sexo { get; set; }

        [Required]
        public int IdGrupo { get; set; }
    }


    public class AlumnoGetDto
    {
        public int Id { get; set; }

        public string NumeroCuenta { get; set; } = string.Empty;

        public string NombreCompleto { get; set; } = string.Empty;

        public DateOnly FechaNacimiento { get; set; }

        public SexoEnum Sexo { get; set; }

        public int IdGrupo { get; set; }

        public string NombreGrupo { get; set; } = string.Empty;
    }
}
