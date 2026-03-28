public class Taller
{
    private Vehiculo? vehiculoActual;
    private string    tipoFalla;
    private int       unidadesAtendidas;

    public Taller()
    {
        this.vehiculoActual    = null;
        this.tipoFalla         = "";
        this.unidadesAtendidas = 0;
    }

    public Vehiculo? GetVehiculo()
    {
        return vehiculoActual;
    }

    public string GetTipoFalla()
    {
        return tipoFalla;
    }

    public int GetUnidadesAtendidas()
    {
        return unidadesAtendidas;
    }

    public bool EstaEnUso()
    {
        return vehiculoActual != null;
    }

    public bool RecibirVehiculo(Vehiculo vehiculo, string falla)
    {
        if (this.vehiculoActual != null)
            return false;

        this.vehiculoActual    = vehiculo;
        this.tipoFalla         = falla;
        this.unidadesAtendidas++;
        return true;
    }

    public void EntregarVehiculo()
    {
        this.vehiculoActual = null;
        this.tipoFalla      = "";
    }
}
