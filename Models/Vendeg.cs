using System.ComponentModel.DataAnnotations;

namespace Fogado.Models;

public class Vendeg {
    [Key] public int Vsorsz { get; set; }

    [Required] [StringLength(100)] public string Vnev { get; set; }

    public int Irsz { get; set; }

    // Navigation property
    public ICollection<Foglalasok>? Foglalasok { get; set; }
}