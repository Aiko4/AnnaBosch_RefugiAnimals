using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace AnnaBosch_RefugiAnimals.AnnaBosch_RefugiAnimals.Model;

[Index(nameof(Nom), IsUnique = true)]
public class Voluntari
{
    public int VoluntariID { get; set; }

    [Required] [MaxLength(50)] public string Nom { get; set; }
    public Torn Torn { get; set; }
    public int MinutsPasseig { get; set; }
    public virtual ICollection<Animal> Animals { get; set; } // Aquí hi afegiràs la col·lecció d'animals (pas 1)

    public Voluntari()
    {
        MinutsPasseig = 0; // el valor per defecte, al CONSTRUCTOR
        Animals = new HashSet<Animal>(); // Aquí hi afegiràs la inicialització de la col·lecció (pas 1)
    }
}