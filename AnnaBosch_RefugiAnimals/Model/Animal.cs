using System.ComponentModel.DataAnnotations;
using AnnaBosch_RefugiAnimals.Model;
using Microsoft.EntityFrameworkCore;

namespace AnnaBosch_RefugiAnimals.AnnaBosch_RefugiAnimals.Model;

public class Animal
{
    [Required]
    public int AnimalID { get; set; }
    [Required]
    [MaxLength(50)]
    public string Nom { get; set; }
    [Required]
    public Especie Especie { get; set; }
    [Required]
    public bool EsFemella  { get; set; }
    [Required]
    public DateTime DataNaixement { get; set; }
    [Required]
    public DateTime DataEntrada { get; set; }
    [Range(0.1, 100)] // falta if de comprovació
    public double Pes { get; set; }
    public bool EstaAdoptat { get; set; }
    public DateTime? DataAdopcio { get; set; }
    [Precision(8,2)]
    public decimal QuotaAdopcio { get; set; }
    public virtual Xip Xip { get; set; }
    public virtual Adoptant? Adoptant { get; set; }
    public virtual Animal? Mare  { get; set; } // un animal pot no tenir cries i, per tant, no ser mare
    public virtual ICollection<Animal> Cries  { get; set; }
    public virtual ICollection<Voluntari> Voluntaris { get; set; }
    public virtual ICollection<Visita> Visites { get; set; }

    public Animal()
    {
        DataEntrada = DateTime.Now;
        EstaAdoptat = false;
        QuotaAdopcio = 0;
        Cries = new HashSet<Animal>();
        Visites = new HashSet<Visita>();

    }
    public override string ToString()
    {
        return $"Animal {{AnimalID = {AnimalID}, Nom = {Nom}, Especie = {Especie}}}";
    }
    
    public int Edat()
    {
        return DateTime.Now.Year - DataNaixement.Year;
    }
}