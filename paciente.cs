namespace models;

using System;
using System.ComponentModel.DataAnnotations;

public class paciente
{
    public int id { get; set; }

    [Required]
    public string nombrecompleto { get; set; } = string.Empty;

    [Required]
    [StringLength(13, MinimumLength = 13)] // validación de 13 caracteres
    public string numeroidentidad { get; set; } = string.Empty;

    public DateTime fechanacimiento { get; set; }

    [Required]
    [MinLength(8)] // validación de 8 dígitos
    public string telefono { get; set; } = string.Empty;

    public bool activo { get; set; } = true;
}
