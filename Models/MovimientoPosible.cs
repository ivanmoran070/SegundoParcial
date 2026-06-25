namespace ProyectoDron.Models;

public class MovimientoPosible
{
    public int X { get; set; }

    public int Y { get; set; }

    public int Grado { get; set; }

    public MovimientoPosible(int x, int y, int grado)
    {
        X = x;
        Y = y;
        Grado = grado;
    }
}