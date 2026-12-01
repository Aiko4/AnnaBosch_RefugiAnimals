using AnnaBosch_RefugiAnimals.AnnaBosch_RefugiAnimals.Model;

namespace RefugiContext.Services;

public class VoluntariService
{
    private readonly Model.RefugiContext _context;
    
    public VoluntariService(Model.RefugiContext context){
        _context = context;
    }

    public bool AssignarAnimal(string nomVoluntari, string codiXip)
    {
        Animal? animal = _context.Animal.FirstOrDefault(a => a.Xip.Codi == codiXip);
        if (animal == null) {Console.WriteLine("L'animal amb xip " + codiXip + " no existeix"); return false; }

        Voluntari? voluntari = _context.Voluntari.FirstOrDefault(a => a.Nom == nomVoluntari);
        
        if (voluntari == null) {Console.WriteLine("El voluntari amb nom " + nomVoluntari + " no existeix"); return false; }
        if (voluntari.Animals.Contains(animal)) { Console.WriteLine("Aquest animal ja esta assignat a aquest voluntari"); return false; }
        
        voluntari.Animals.Add(animal);
        Console.WriteLine("Voluntari " + nomVoluntari + " assignat de l'animal amb xip " + codiXip);
        _context.SaveChanges();
        return true;
    }

    public bool DesassignarAnimal(string nomVoluntari, string codiXip)
    {
        Animal? animal = _context.Animal.FirstOrDefault(a => a.Xip.Codi == codiXip);
        if (animal == null) {Console.WriteLine("L'animal amb xip " + codiXip + " no existeix"); return false; }

        Voluntari? voluntari = _context.Voluntari.FirstOrDefault(a => a.Nom == nomVoluntari);
        
        if (voluntari == null) {Console.WriteLine("El voluntari amb nom " + nomVoluntari + " no existeix"); return false; }
        if (!voluntari.Animals.Contains(animal)) { Console.WriteLine("Aquest animal no esta assignat a aquest voluntari"); return false; }
        
        voluntari.Animals.Remove(animal);
        Console.WriteLine("Voluntari " + nomVoluntari + " desassignat de l'animal amb xip " + codiXip);
        return true;
    }
}