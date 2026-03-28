public class Vehiculo
{
    private Propulsor propulsor;
    private string    fabricante;
    private string    version;
    private double    costoReparaciones;

    public Vehiculo(string fabricante, string version)
    {
        this.fabricante        = fabricante;
        this.version           = version;
        this.propulsor         = new Propulsor(100);
        this.costoReparaciones = 0;
    }

    public Propulsor GetPropulsor()
    {
        return propulsor;
    }

    public string GetFabricante()
    {
        return fabricante;
    }

    public string GetVersion()
    {
        return version;
    }

    public double GetCostoReparaciones()
    {
        return costoReparaciones;
    }

    public void RegistrarCosto(double importe)
    {
        costoReparaciones += importe;
    }
}
