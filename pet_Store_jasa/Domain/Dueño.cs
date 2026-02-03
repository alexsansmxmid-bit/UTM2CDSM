namespace pet_Store_jasa.Domain;

public class Dueño
{
    public string? Nombre { get; set; }
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
    public Mascota? Mascota { get; set; }
}
