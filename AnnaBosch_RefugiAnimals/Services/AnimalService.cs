using AnnaBosch_RefugiAnimals.AnnaBosch_RefugiAnimals.Model;

namespace RefugiContext.Services;

public class AnimalService
{
    private readonly Model.RefugiContext _context;

    public AnimalService(Model.RefugiContext context){
        _context = context;
    }

    public List<Animal> GetDisponibles(Especie especie)
    {
        return _context.Animal
            .Where(a => a.Especie == especie && a.EstaAdoptat == false)
            .OrderBy(a => a.DataEntrada)
            .ToList();
    }

    public void MostraAnimal(string codiXip)
    {
        Animal? animal = _context.Animal.FirstOrDefault(a => a.Xip.Codi == codiXip);
        if (animal == null) { Console.WriteLine("L'animal no existeix l'animal amb xip " + codiXip); return; }

        if (animal.Cries.Count == 0)
        {
            Console.WriteLine("Mostrem animal amb xip " + codiXip + ":");
            Console.WriteLine("> " + animal.Nom + " (" + animal.Especie + ") - xip " + codiXip);
            Console.WriteLine("> Mare: " + (animal.Mare?.Nom ?? "sense mare"));
            Console.WriteLine("> Cries: cap");
        }
        else
        {
            Console.WriteLine("Mostrem animal amb xip " + codiXip + ":");
            Console.WriteLine("> " + animal.Nom + " (" + animal.Especie + ") - xip " + codiXip);
            Console.WriteLine("> Mare: " + (animal.Mare?.Nom ?? "sense mare"));
            Console.WriteLine("> Cries:");
            foreach (var c in animal.Cries)
            {
                Console.WriteLine(" - " + c.Nom + " - " + c.Xip.Codi);
            }       
        }
        
        Console.WriteLine("");
    }

    public bool CanviarMare(string codiXipCria, string? codiXipMare)
    {
        Animal? cria = _context.Animal.FirstOrDefault(a => a.Xip.Codi == codiXipCria);
        if (cria == null) { Console.WriteLine("No existeix l'animal amb xip " + codiXipCria); return false; }

        if (codiXipMare == null)
        {
            if (cria.Mare == null) { Console.WriteLine("La cria " + cria.Nom + " ja no té mare"); return false; }
            
            string nomMAnterior = cria.Mare.Nom;
            cria.Mare = null;
            Console.WriteLine("La cria " + cria.Nom + " ja no té mare (abans: " + nomMAnterior + ")");
        }
        else
        {
            Animal? mare = _context.Animal.FirstOrDefault(a => a.Xip.Codi == codiXipMare);
            if (mare == null) { Console.WriteLine("No existeix l'animal amb xip " + codiXipMare); return false; }
            if (!mare.EsFemella) { Console.WriteLine(mare.Nom + " és mascle: no pot ser mare"); return false; }
            if (cria.Xip.Codi == mare.Xip.Codi) { Console.WriteLine("Un animal no pot ser la seva pròpia mare"); return false; }
            if (cria.Mare?.Xip.Codi == mare.Xip.Codi) { Console.WriteLine("La cria " + cria.Nom + " ja té aquesta mare"); return false; }

            cria.Mare = mare;
            Console.WriteLine("La cria " + cria.Nom + " té una nova mare: " + mare.Nom);
            return true;
        }

        _context.SaveChanges();
        return true;
    }

    public void EstadistiquesPerEspecie()
    {
        //per cada espècie, nombre d'animals, quants estan adoptats,
        //quants disponibles i pes mitjà; ordenat de l'espècie amb més
        //animals a la que en té menys. Una sola consulta LINQ amb GroupBy.

        var perEspecie = _context.Animal
            .GroupBy(a => a.Especie)
            .Select(g => new
            {
                Animal = g.Key,
                NombreAnimals = g.Count(),
                Disponible = g.Count(a => a.EstaAdoptat == false),
                Adoptat = g.Count(a => a.EstaAdoptat == true),
                PesMitja = g.Average(a => a.Pes)

            })
            .OrderByDescending(x => x.NombreAnimals)
            .ToList();

        foreach (var x in perEspecie)
            Console.WriteLine($"{x.Animal}: {x.NombreAnimals} animals, {x.Disponible} disponibles, {x.Adoptat} adoptats, {x.PesMitja} pes mitjà");
    }

    public List<Animal> AnimalsPendents()
    {
        return _context.Animal
            .Where(a => !a.EstaAdoptat || a.Cries.Any(m => !m.EstaAdoptat))
            .ToList<Animal>();
    }
}