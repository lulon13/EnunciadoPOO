public class Propulsor
{
    private int nivelAceite;
    private int caballosFuerza;

    public Propulsor(int potencia)
    {
        this.caballosFuerza = potencia;
        this.nivelAceite    = 0;
    }

    public int GetNivelAceite()
    {
        return nivelAceite;
    }

    public int GetCaballosFuerza()
    {
        return caballosFuerza;
    }

    public void SetNivelAceite(int litros)
    {
        this.nivelAceite = litros;
    }

    public void SetCaballosFuerza(int potencia)
    {
        this.caballosFuerza = potencia;
    }
}
