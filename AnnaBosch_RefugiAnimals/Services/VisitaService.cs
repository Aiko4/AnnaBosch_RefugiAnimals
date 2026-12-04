using AnnaBosch_RefugiAnimals.AnnaBosch_RefugiAnimals.Model;
using AnnaBosch_RefugiAnimals.Model;

namespace AnnaBosch_RefugiAnimals.Services;

public class VisitaService
{
    private readonly global::Model.RefugiContext _context;

    public VisitaService(global::Model.RefugiContext context)
    {
        _context = context;
    }

    public void GenerarVisites(int quantes)
    {
        List<Animal> animals = _context.Animal.ToList();
        if (animals.Count == 0)
        {
            Console.WriteLine("No hi ha animals");
            return;
        }

        Random random = new Random();
        Motiu[] motius = Enum.GetValues<Motiu>();

        for (int i = 0; i < quantes; i++)
        {
            Animal animal = animals[random.Next(animals.Count)];
            DateTime data = DateTime.Today.AddDays(-random.Next(1, 366));       // dins dels últims 365 dies
            Motiu motiu = motius[random.Next(motius.Length)];
            int cost = random.Next(20, 201);                                    // entre 20 i 200 euros

            _context.Visita.Add(new Visita() { Data = data, Motiu = motiu, Cost = cost, Animal = animal });
            Console.WriteLine($"{animal.Nom} · {data:dd/MM/yyyy} · {motiu} · {cost} €");
        }

        _context.SaveChanges();
    }
}