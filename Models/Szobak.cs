using System.ComponentModel.DataAnnotations;

namespace Fogado.Models;

public class Szobak {
    [Key] public int Szazon { get; set; }

    [Required] [StringLength(100)] public string Sznev { get; set; }

    public int Agy { get; set; }
    public int Potagy { get; set; }

    // Navigation property
    public ICollection<Foglalasok>? Foglalasok { get; set; }
}