using pet_Store_jasa.Domain;
using pet_Store_jasa.Application;

// Sample Data
var mascotas = new List<Mascota>
{
    new Mascota { Nombre = "Mishu", Tipo = TipoMascota.Gato, Edad = 3, Genero = Genero.Macho },
    new Mascota { Nombre = "Firulais", Tipo = TipoMascota.Perro, Edad = 5, Genero = Genero.Macho },
    new Mascota { Nombre = "Piolin", Tipo = TipoMascota.Ave, Edad = 1, Genero = Genero.Macho },
    new Mascota { Nombre = "Nemo", Tipo = TipoMascota.Reptil, Edad = 2, Genero = Genero.Hembra },
    new Mascota { Nombre = "Garfield", Tipo = TipoMascota.Gato, Edad = 7, Genero = Genero.Macho }
};

var dueños = new List<Dueño>
{
    new Dueño { Nombre = "Juan", Direccion = "Calle 1", Telefono = "123", Mascota = mascotas[0] },
    new Dueño { Nombre = "Maria", Direccion = "Calle 2", Telefono = "456", Mascota = mascotas[1] },
    new Dueño { Nombre = "Pedro", Direccion = "Calle 3", Telefono = "789", Mascota = mascotas[2] },
    new Dueño { Nombre = "Luis", Direccion = "Calle 4", Telefono = "101", Mascota = mascotas[3] },
    new Dueño { Nombre = "Ana", Direccion = "Calle 5", Telefono = "112", Mascota = mascotas[4] }
};

var useCases = new PetUseCases(mascotas, dueños);

Console.WriteLine("--- Todas las mascotas ---");
useCases.GetAllMascotas().ForEach(m => Console.WriteLine($"{m.Nombre} ({m.Tipo})"));

Console.WriteLine("\n--- Mascotas que son gatos ---");
useCases.GetGatos().ForEach(g => Console.WriteLine($"{g.Nombre}"));

Console.WriteLine("\n--- Dueños que tienen perros ---");
useCases.GetDueñosConPerros().ForEach(d => Console.WriteLine($"{d.Nombre}"));

Console.WriteLine("\n--- Todos los dueños ---");
useCases.GetAllDueños().ForEach(d => Console.WriteLine($"{d.Nombre}"));