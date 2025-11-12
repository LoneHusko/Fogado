using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fogado.Models;

public class Foglalasok {
    [Key] public int Fsorsz { get; set; }

    [ForeignKey("Vendeg")] public int VendegId { get; set; }

    [ForeignKey("Szoba")] public int SzobaId { get; set; }

    public DateTime Erk { get; set; }
    public DateTime Tav { get; set; }
    public int Fo { get; set; }

    // Navigation properties
    public Vendeg? Vendeg { get; set; }
    public Szobak? Szoba { get; set; }
}