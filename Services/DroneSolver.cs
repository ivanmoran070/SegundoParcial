using ProyectoDron.Models;

namespace ProyectoDron.Services;

public class DroneSolver
{
    private readonly int[,] tablero;
    private readonly int n;

    private readonly List<Movimiento> recorrido = new();

    private static readonly int[] movX =
    {
        -2, -2,
         2,  2,
        -1, -1,
         1,  1
    };

    private static readonly int[] movY =
    {
        -1,  1,
        -1,  1,
        -2,  2,
        -2,  2
    };

    public DroneSolver(int n)
    {
        this.n = n;
        tablero = new int[n, n];

        InicializarTablero();
    }

    private void InicializarTablero()
    {
        int fila = 0;

        while (fila < n)
        {
            int columna = 0;

            while (columna < n)
            {
                tablero[fila, columna] = -1;
                columna++;
            }

            fila++;
        }
    }

    public int[,] ObtenerTablero()
    {
        return tablero;
    }

    public List<Movimiento> ObtenerRecorrido()
    {
        return recorrido;
    }

    private bool EsValido(int x, int y)
    {
        return x >= 0 &&
               x < n &&
               y >= 0 &&
               y < n;
    }

    private bool EstaLibre(int x, int y)
    {
        return tablero[x, y] == -1;
    }

    private int CalcularGrado(int x, int y)
    {
        int grado = 0;
        int i = 0;

        while (i < 8)
        {
            int nuevoX = x + movX[i];
            int nuevoY = y + movY[i];

            if (EsValido(nuevoX, nuevoY) &&
                EstaLibre(nuevoX, nuevoY))
            {
                grado++;
            }

            i++;
        }

        return grado;
    }

    private List<MovimientoPosible> ObtenerMovimientosOrdenados(int x, int y)
    {
        List<MovimientoPosible> movimientos = new();

        int i = 0;

        while (i < 8)
        {
            int nuevoX = x + movX[i];
            int nuevoY = y + movY[i];

            if (EsValido(nuevoX, nuevoY) &&
                EstaLibre(nuevoX, nuevoY))
            {
                int grado = CalcularGrado(nuevoX, nuevoY);

                movimientos.Add(
                    new MovimientoPosible(
                        nuevoX,
                        nuevoY,
                        grado
                    )
                );
            }

            i++;
        }

        movimientos.Sort(
            (a, b) => a.Grado.CompareTo(b.Grado)
        );

        return movimientos;
    }

    public int ContarAlcanzables(int inicioX, int inicioY)
    {
        bool[,] visitado = new bool[n, n];

        return DFS(inicioX, inicioY, visitado);
    }

    private int DFS(int x, int y, bool[,] visitado)
    {
        visitado[x, y] = true;

        int cantidad = 1;

        int i = 0;

        while (i < 8)
        {
            int nuevoX = x + movX[i];
            int nuevoY = y + movY[i];

            if (EsValido(nuevoX, nuevoY) &&
                !visitado[nuevoX, nuevoY])
            {
                cantidad += DFS(
                    nuevoX,
                    nuevoY,
                    visitado
                );
            }

            i++;
        }

        return cantidad;
    }

    public bool Resolver(int inicioX, int inicioY)
    {
        InicializarTablero();

        recorrido.Clear();

        int alcanzables =
            ContarAlcanzables(
                inicioX,
                inicioY
            );

        tablero[inicioX, inicioY] = 0;

        recorrido.Add(
            new Movimiento(
                0,
                inicioX,
                inicioY
            )
        );

        return ResolverRecursivo(
            inicioX,
            inicioY,
            1,
            alcanzables
        );
    }

    private bool ResolverRecursivo(
        int x,
        int y,
        int paso,
        int objetivo)
    {
        if (paso == objetivo)
        {
            return true;
        }

        List<MovimientoPosible> movimientos =
            ObtenerMovimientosOrdenados(x, y);

        int indice = 0;

        while (indice < movimientos.Count)
        {
            MovimientoPosible movimiento =
                movimientos[indice];

            tablero[movimiento.X, movimiento.Y] = paso;

            recorrido.Add(
                new Movimiento(
                    paso,
                    movimiento.X,
                    movimiento.Y
                )
            );

            bool exito =
                ResolverRecursivo(
                    movimiento.X,
                    movimiento.Y,
                    paso + 1,
                    objetivo
                );

            if (exito)
            {
                return true;
            }

            tablero[movimiento.X, movimiento.Y] = -1;

            recorrido.RemoveAt(
                recorrido.Count - 1
            );

            indice++;
        }

        return false;
    }

    public void MostrarTablero()
    {
        int fila = 0;

        while (fila < n)
        {
            int columna = 0;

            while (columna < n)
            {
                if (tablero[fila, columna] == -1)
                {
                    Console.Write("  . ");
                }
                else
                {
                    Console.Write(
                        $"{tablero[fila, columna],4}"
                    );
                }

                columna++;
            }

            Console.WriteLine();
            fila++;
        }
    }
}