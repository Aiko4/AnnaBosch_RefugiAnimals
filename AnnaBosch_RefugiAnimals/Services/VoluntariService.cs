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

    public void LlistatVoluntaris(int minAnimals)
    {
        var llista = _context.Voluntari
            .Where(v => v.Animals.Count >= minAnimals)
            .OrderByDescending(v => v.Animals.Count)
            .Select(p => new { p.Nom, p.Torn, Animal = p.Animals.Count })
            .ToList();
        
        int n = 1;
        foreach (var x in llista)
        {
            Console.WriteLine($"{n}. {x.Nom} ({x.Torn}) - Animals: {x.Animal}");
            n++;
        }
    }
    
    /*
    
    public List<Voluntari> VoluntarisDeSeniors()
    {
        Animal? animal = _context.Animal.Single();
        int edat = DateTime.Now.Year - animal.DataNaixement.Year;
        return _context.Animal
            .Where()
            .ToList();
    }
    
    */
}