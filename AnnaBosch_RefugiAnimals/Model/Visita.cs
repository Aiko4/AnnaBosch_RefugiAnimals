using System.ComponentModel.DataAnnotations;
using AnnaBosch_RefugiAnimals.AnnaBosch_RefugiAnimals.Model;

namespace AnnaBosch_RefugiAnimals.Model;

public class Visita
{
    [Required]
    public int VisitaID { get; set; }
    public DateTime Data { get; set; }
    public Motiu Motiu { get; set; }
    public int Cost { get; set; }
    public virtual Animal Animal { get; set; }
}