using AnnaBosch_RefugiAnimals.AnnaBosch_RefugiAnimals.Model;
using AnnaBosch_RefugiAnimals.Services;
using RefugiContext.Services;

namespace RefugiContext
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using
                (var
                 ctx = new Model.RefugiContext()) // com el try-with-resources de Java: tanca el context en acabar el bloc
            {
                ctx.Database.EnsureDeleted();
                ctx.Database.EnsureCreated();

                var luna = new Animal()
                {
                    Nom = "Luna", Especie = Especie.GOS, EsFemella = true, Pes = 22.5,
                    DataNaixement = new DateTime(2020, 3, 14), DataEntrada = new DateTime(2025, 2, 10),
                    Xip = new Xip() { Codi = "724098100000001" }
                };
                var scooby = new Animal()
                {
                    Nom = "Scooby", Especie = Especie.GOS, EsFemella = false, Pes = 31,
                    DataNaixement = new DateTime(2019, 7, 2), DataEntrada = new DateTime(2024, 11, 5),
                    Xip = new Xip() { Codi = "724098100000002" }
                };
                var lassie = new Animal()
                {
                    Nom = "Lassie", Especie = Especie.GOS, EsFemella = true, Pes = 12.8,
                    DataNaixement = new DateTime(2023, 1, 20), DataEntrada = new DateTime(2025, 9, 1),
                    Xip = new Xip() { Codi = "724098100000003" }
                };
                var milu = new Animal()
                {
                    Nom = "Milú", Especie = Especie.GOS, EsFemella = false, Pes = 18,
                    DataNaixement = new DateTime(2021, 5, 9), DataEntrada = new DateTime(2024, 6, 15),
                    Xip = new Xip() { Codi = "724098100000004" }
                };

                // 3 gats
                var felix = new Animal()
                {
                    Nom = "Felix", Especie = Especie.GAT, EsFemella = false, Pes = 3.9,
                    DataNaixement = new DateTime(2022, 4, 11), DataEntrada = new DateTime(2025, 3, 22),
                    Xip = new Xip() { Codi = "724098100000005" }
                };
                var duquessa = new Animal()
                {
                    Nom = "Duquessa", Especie = Especie.GAT, EsFemella = true, Pes = 4.2,
                    DataNaixement = new DateTime(2021, 12, 1), DataEntrada = new DateTime(2024, 12, 30),
                    Xip = new Xip() { Codi = "724098100000006" }
                };
                var garfield = new Animal()
                {
                    Nom = "Garfield", Especie = Especie.GAT, EsFemella = false, Pes = 5.6,
                    DataNaixement = new DateTime(2018, 8, 17), DataEntrada = new DateTime(2025, 7, 7),
                    Xip = new Xip() { Codi = "724098100000007" }
                };

                // 1 conill i 1 au
                var bugs = new Animal()
                {
                    Nom = "Bugs", Especie = Especie.CONILL, EsFemella = false, Pes = 1.8,
                    DataNaixement = new DateTime(2024, 2, 3), DataEntrada = new DateTime(2025, 5, 12),
                    Xip = new Xip() { Codi = "724098100000008" }
                };
                var piolin = new Animal()
                {
                    Nom = "Piolin", Especie = Especie.AU, EsFemella = false, Pes = 0.3,
                    DataNaixement = new DateTime(2023, 9, 25), DataEntrada = new DateTime(2025, 8, 19),
                    Xip = new Xip() { Codi = "724098100000009" }
                };

                // Persistim: un sol Add de l'animal insereix també el seu xip, NO cal ctx.Xip.Add(...)
                ctx.Animal.Add(luna);
                ctx.Animal.Add(scooby);
                ctx.Animal.Add(lassie);
                ctx.Animal.Add(milu);
                ctx.Animal.Add(felix);
                ctx.Animal.Add(duquessa);
                ctx.Animal.Add(garfield);
                ctx.Animal.Add(bugs);
                ctx.Animal.Add(piolin);

                ctx.SaveChanges();

                Console.WriteLine("\n=== ANIMALS I XIPS ===");
                List<Animal> animals = ctx.Animal.ToList();
                foreach (Animal a in animals)
                {
                    Console.WriteLine($"{a} · {a.Xip}");
                }
            }

            //Exercici 1 - Obtenir animals disponibles per espècie
            using (var ctx3 = new Model.RefugiContext())
            {
                Console.WriteLine("\n=== EXERCICI 1: LLISTAT D'ANIMALS DISPONIBLES PER ESPÈCIE ===");
                AnimalService animalService = new AnimalService(ctx3);

                //Obtenir animals disponibles de la espècie GOS
                List<Animal> animals = animalService.GetDisponibles(Especie.GOS);
                if (animals.Count == 0)
                {
                    Console.WriteLine($"No hi ha animals de la especie GOS");
                }
                else
                {
                    Console.WriteLine($"Hi ha {animals.Count} animals de la especie GOS");
                    foreach (var a in animals)
                    {
                        Console.WriteLine($"{a}");
                    }
                }

                //Obtenir animals disponibles de l'espècie ALTRES
                List<Animal> altres = animalService.GetDisponibles(Especie.ALTRES);
                if (altres.Count == 0)
                {
                    Console.WriteLine("No hi ha animals disponibles de l'espècie ALTRES");
                }
            }

            using (var ctx4 = new Model.RefugiContext())
            {
                ctx4.Adoptant.Add(new Adoptant()
                    { DNI = "12345678Z", Nom = "Marta", Cognoms = "Puig Soler", TeJardi = true });
                ctx4.Adoptant.Add(new Adoptant()
                    { DNI = "87654321X", Nom = "Pau", Cognoms = "Ferrer Vidal", TeJardi = false });
                ctx4.SaveChanges();

                //abans de llegir: buida el que recorda i et força a llegir de la BD
                ctx4.ChangeTracker.Clear();

                AdoptantService adoptantService = new AdoptantService(ctx4);
                Console.WriteLine("\n=== EXERCICI 2: LLISTAT D'ADOPTANTS ===");
                foreach (Adoptant adoptant in adoptantService.GetAdoptants())
                {
                    Console.WriteLine($" > {adoptant} · animals: {adoptant.Animals.Count}");
                    foreach (Animal animal in adoptant.Animals)
                    {
                        Console.WriteLine($"  - {animal.Nom} ({animal.Especie})");
                    }
                }
            }

            //Exercici 3 - Adopció d'animals
            using (var ctx5 = new Model.RefugiContext())
            {
                AdoptantService adoptantService = new AdoptantService(ctx5);
                Console.WriteLine("\n=== EXERCICI 3: ADOPTEM ANIMALS  ===");
                adoptantService.Adoptar("00000000A", "724098100000001"); // l'adoptant no existeix
                adoptantService.Adoptar("12345678Z", "000000000000000"); // l'animal no existeix
                adoptantService.Adoptar("87654321X", "724098100000001"); // l'adoptant no te jardí
                adoptantService.Adoptar("12345678Z", "724098100000001"); // tot correcte, s'adopta
                adoptantService.Adoptar("87654321X", "724098100000001"); // l'animal ja esta adoptat

                //abans de llegir: buida el que recorda i et força a llegir de la BD
                ctx5.ChangeTracker.Clear();

                //Mostrem llistat d'adoptants
                Console.WriteLine("\nMostrem llistat d'adoptants actualitzada:");
                foreach (Adoptant adoptant in adoptantService.GetAdoptants())
                {
                    Console.WriteLine($" > {adoptant} · animals: {adoptant.Animals.Count}");
                    foreach (Animal animal in adoptant.Animals)
                    {
                        Console.WriteLine($"  - {animal.Nom} ({animal.Especie})");
                    }
                }
            }

            //Exercici 4 - Retornem animals al refugi
            using (var ctx6 = new Model.RefugiContext())
            {
                Console.WriteLine("\n=== EXERCICI 4: RETORN D'ANIMALS ===");
                AdoptantService adoptantService = new AdoptantService(ctx6);
                //adoptantService.Retornar("724098100000001");    //es retorna un adoptat
                adoptantService.Retornar("724098100000007"); //es retorna un NO adoptat
                adoptantService.Retornar("000000000000000"); //es retorna que no existeix

                //Mostrem llistat d'adoptants
                Console.WriteLine("\nMostrem llistat d'adoptants actualitzada:");
                foreach (Adoptant adoptant in adoptantService.GetAdoptants())
                {
                    Console.WriteLine($" > {adoptant} · animals: {adoptant.Animals.Count}");
                    foreach (Animal animal in adoptant.Animals)
                    {
                        Console.WriteLine($"  - {animal.Nom} ({animal.Especie})");
                    }
                }
            }

            // BLOC 3 - Exercici 2
            using (var ctxFamilia = new Model.RefugiContext())
            {
                var nala = new Animal()
                {
                    Nom = "Nala", Especie = Especie.GOS, EsFemella = true, Pes = 22,
                    DataNaixement = DateTime.Today.AddYears(-9), Mare = null,
                    Xip = new Xip() { Codi = "724098100000011" }
                };
                var coco = new Animal()
                {
                    Nom = "Coco", Especie = Especie.GOS, EsFemella = true, Pes = 18,
                    DataNaixement = DateTime.Today.AddYears(-5), Mare = nala,
                    Xip = new Xip() { Codi = "724098100000012" }
                };
                var rocky = new Animal()
                {
                    Nom = "Rocky", Especie = Especie.GOS, EsFemella = false, Pes = 5,
                    DataNaixement = DateTime.Today.AddMonths(-4), Mare = coco,
                    Xip = new Xip() { Codi = "724098100000013" }
                };
                var bimba = new Animal()
                {
                    Nom = "Bimba", Especie = Especie.GOS, EsFemella = true, Pes = 4.5,
                    DataNaixement = DateTime.Today.AddMonths(-4), Mare = coco,
                    Xip = new Xip() { Codi = "724098100000014" }
                };

                ctxFamilia.Animal.Add(nala);
                ctxFamilia.Animal.Add(coco);
                ctxFamilia.Animal.Add(rocky);
                ctxFamilia.Animal.Add(bimba);

                ctxFamilia.SaveChanges();
            }

            using (var ctx7 = new Model.RefugiContext())
            {
                //Exercici 3 - Mostrar animals
                Console.WriteLine("\n=== EXERCICI 3: MOSTEM LLISTA D'ANIMALS AMB MARES I CRIES ===");
                AnimalService animalService = new AnimalService(ctx7);
                animalService.MostraAnimal("724098100000011");
                animalService.MostraAnimal("724098100000012");
                animalService.MostraAnimal("724098100000014");
            }

            using (var ctx8 = new Model.RefugiContext())
            {
                //Exercici 4 - Canviem de mare
                Console.WriteLine("\n=== EXERCICI 4: CANVIEM DE MARE ===");
                AnimalService animalService = new AnimalService(ctx8);
                animalService.CanviarMare("000000000000000", "724098100000011"); // la cria no existeix
                animalService.CanviarMare("724098100000013", "000000000000000"); // la mare no existeix
                animalService.CanviarMare("724098100000014", "724098100000013"); // la mare és mascle (el Rocky)
                animalService.CanviarMare("724098100000012",
                    "724098100000012"); // la Coco no pot ser la seva pròpia mare
                animalService.CanviarMare("724098100000013", "724098100000012"); // el Rocky ja té la Coco de mare
                animalService.CanviarMare("724098100000013",
                    "724098100000011"); // tot correcte: el Rocky passa a tenir la Nala de mare
                animalService.CanviarMare("724098100000014", null); // tot correcte: la Bimba es queda sense mare

                //abans de llegir: buida el que recorda i et força a llegir de la BD
                ctx8.ChangeTracker.Clear();

                Console.WriteLine("\nMostrem com ha quedat a la BD:");
                animalService.MostraAnimal("724098100000011");
                animalService.MostraAnimal("724098100000012");
                animalService.MostraAnimal("724098100000014");
            }

            using (var ctxVoluntaris = new Model.RefugiContext())
            {
                List<Animal> animals = ctxVoluntaris.Animal.OrderBy(a => a.AnimalID).Take(3).ToList();

                var aina = new Voluntari() { Nom = "Aina", Torn = Torn.MATI };
                var joan = new Voluntari() { Nom = "Joan", Torn = Torn.TARDA };
                var nuria = new Voluntari() { Nom = "Núria", Torn = Torn.CAP_DE_SETMANA }; // sense animals de moment

                aina.Animals.Add(animals[0]);
                aina.Animals.Add(animals[1]);
                joan.Animals.Add(animals[2]);
                ctxVoluntaris.Voluntari.AddRange(aina, joan, nuria);
                ctxVoluntaris.SaveChanges();
            }

            // Exercici - Assignar i desassignar animals a voluntaris
            using (var ctxVoluntaris2 = new Model.RefugiContext())
            {
                VoluntariService voluntariService = new VoluntariService(ctxVoluntaris2);

                Console.WriteLine("\n=== EXERCICI: ASSIGNAR ANIMALS A VOLUNTARIS ===");

                // Cas 1 - El xip no existeix
                voluntariService.AssignarAnimal("Aina", "000000000000000");

                // Cas 2 - El voluntari no existeix
                voluntariService.AssignarAnimal("Desconegut", "724098100000001");

                // Cas 3 - L'animal ja està assignat al voluntari
                voluntariService.AssignarAnimal("Aina", "724098100000001");

                // Cas 4 - Assignació correcta d'un animal
                voluntariService.AssignarAnimal("Núria", "724098100000004");

                // Cas 5 - Tornem a assignar el mateix animal
                voluntariService.AssignarAnimal("Núria", "724098100000004");

                // Buidem el ChangeTracker per forçar la lectura de la BD
                ctxVoluntaris2.ChangeTracker.Clear();
            }


            // Exercici - Desassignar animals de voluntaris
            using (var ctxVoluntaris3 = new Model.RefugiContext())
            {
                VoluntariService voluntariService = new VoluntariService(ctxVoluntaris3);

                Console.WriteLine("\n=== EXERCICI: DESASSIGNAR ANIMALS DE VOLUNTARIS ===");

                // Cas 1 - El xip no existeix
                voluntariService.DesassignarAnimal("Aina", "000000000000000");

                // Cas 2 - El voluntari no existeix
                voluntariService.DesassignarAnimal("Desconegut", "724098100000001");

                // Cas 3 - L'animal no està assignat a aquest voluntari
                voluntariService.DesassignarAnimal("Núria", "724098100000001");

                // Cas 4 - Desassignació correcta
                voluntariService.DesassignarAnimal("Núria", "724098100000004");

                // Cas 5 - Tornem a desassignar el mateix animal
                voluntariService.DesassignarAnimal("Núria", "724098100000004");

                // Buidem el ChangeTracker per forçar la lectura de la BD
                ctxVoluntaris3.ChangeTracker.Clear();
            }

            using (var ctx9 = new Model.RefugiContext())
            {
                AnimalService animalService = new AnimalService(ctx9);
                Console.WriteLine("\n=== ANIMALS PER ESPÈCIE ===");
                animalService.EstadistiquesPerEspecie();
            }
            /*
            // esborrem a la Nala
            using (var ctx10 = new Model.RefugiContext())
            {
                Animal? animal = ctx10.Animal.Single(a => a.Nom == "Nala");
                ctx10.Animal.Remove(animal);
                ctx10.SaveChanges();
                // com que la relacio establerta a RefugiContext es .OnDelete(DeleteBehavior.SetNull); Coco passa a tenir la mare com a null
                // si la relació passa a ser .OnDelete(DeleteBehavior.Restrict);, el programa peta
            }

            // esborrem un adoptant amb un animal adoptat
            using (var ctx11 = new Model.RefugiContext())
            {
                Adoptant? adoptant = ctx11.Adoptant.Single(a => a.Nom == "Marta");
                ctx11.Adoptant.Remove(adoptant);
                ctx11.SaveChanges();
                // succeeix el mateix esdeveniment que amb Animal.Remove() ja que a RefugiContext la relació també es .OnDelete(DeleteBehavior.SetNull)
                // els animals passen a tenir com a Adoptant = null pero EstatAdoptat no s'actualitza
            }


            // esborrem un voluntari
            using (var ctx12 = new Model.RefugiContext())
            {
                Voluntari? voluntari = ctx12.Voluntari.Single(a => a.Nom == "Aina");
                ctx12.Voluntari.Remove(voluntari);
                ctx12.SaveChanges();
                // quan borrem un voluntari que té animals assignats, es borra automaticament qualsevol registre a Cura on aquell voluntari hi apareix
            }
            */

            // llistar animals sense adoptar o amb cries sense adoptar
            using (var ctx13 = new Model.RefugiContext())
            {
                AdoptantService adoptantService = new AdoptantService(ctx13);
                adoptantService.Adoptar("12345678Z", "724098100000011");
                AnimalService animalService = new AnimalService(ctx13);
                List<Animal> senseAdoptar = animalService.AnimalsPendents();
                
                Console.WriteLine("\n=== ANIMALS SENSE ADOPTAR O AMB CRIES SENSE ADOPTAR ===");
                foreach (var a in senseAdoptar)
                {
                    Console.WriteLine($"{a}");
                }

                ctx13.SaveChanges();

            }

            // llistar voluntaris
            using (var ctx14 = new Model.RefugiContext())
            {
                VoluntariService voluntariService = new VoluntariService(ctx14);
                Console.WriteLine("\n=== LLISTAT DE VOLUNTARIS ===");
                voluntariService.LlistatVoluntaris(1);
            }
            
            // generar visites
            using (var ctx15 = new Model.RefugiContext())
            {
                VisitaService visitaService = new VisitaService(ctx15);
                Console.WriteLine("\n=== GENERAR VISITES ===");
                visitaService.GenerarVisites(30);
            }
            
            
            // EXPERIMENT esborrar un animal amb visites -> LES VISITES D'AQUELL ANIMAL S'ESBORREN
            using (var ctx16 = new Model.RefugiContext())
            {
                Console.WriteLine("\n=== ESBORRAR UN ANIMAL AMB VISITES ===");  // si fiquem la relacio com a RESTRICT, el programa peta
                Animal? animal = ctx16.Animal.Single(a => a.Nom == "Nala");
                ctx16.Animal.Remove(animal);
                VisitaService visitaService = new VisitaService(ctx16);
                visitaService.GenerarVisites(30);
            }
            
            /*
            // OPCIONAL (no esta acabat)
            using (var ctx17 = new Model.RefugiContext())
            {
                Console.WriteLine("\n=== ESBORRAR UN ANIMAL AMB VISITES ===");  // si fiquem la relacio com a RESTRICT, el programa peta
                VoluntariService voluntariService = new VoluntariService(ctx17);
                voluntariService.AssignarAnimal("Nuria", "724098100000011");
                voluntariService.AssignarAnimal("Joan", "724098100000012");
                voluntariService.VoluntarisDeSeniors();
            }
            */
        }
    }
}