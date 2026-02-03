using pet_Store_jasa.Domain;

namespace pet_Store_jasa.Application;

public class PetUseCases
{
    private List<Mascota> _mascotas;
    private List<Dueño> _dueños;

    public PetUseCases(List<Mascota> mascotas, List<Dueño> dueños)
    {
        _mascotas = mascotas;
        _dueños = dueños;
    }

    public List<Mascota> GetAllMascotas()
    {
        return _mascotas;
    }

    public List<Mascota> GetGatos()
    {
        return _mascotas.Where(m => m.Tipo == TipoMascota.Gato).ToList();
    }

    public List<Dueño> GetDueñosConPerros()
    {
        return _dueños.Where(d => d.Mascota?.Tipo == TipoMascota.Perro).ToList();
    }

    public List<Dueño> GetAllDueños()
    {
        return _dueños;
    }
}
