using Npgsql;
using ProyectoDron.Models;

namespace ProyectoDron.Data;

public class DatabaseManager
{
    private readonly string connectionString;

    public DatabaseManager(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public int GuardarEjecucion(
        int terrenoN,
        int inicioX,
        int inicioY)
    {
        using var conexion =
            new NpgsqlConnection(connectionString);

        conexion.Open();

        string sql =
        """
        INSERT INTO tb_master_control
        (
            terreno_n,
            coord_x,
            coord_y
        )
        VALUES
        (
            @n,
            @x,
            @y
        )
        RETURNING id;
        """;

        using var cmd =
            new NpgsqlCommand(sql, conexion);

        cmd.Parameters.AddWithValue("@n", terrenoN);
        cmd.Parameters.AddWithValue("@x", inicioX);
        cmd.Parameters.AddWithValue("@y", inicioY);

        return Convert.ToInt32(
            cmd.ExecuteScalar()
        );
    }

    public void GuardarMovimientos(
        int masterId,
        List<Movimiento> movimientos)
    {
        using var conexion =
            new NpgsqlConnection(connectionString);

        conexion.Open();

        using var transaccion =
            conexion.BeginTransaction();

        try
        {
            int indice = 0;

            while (indice < movimientos.Count)
            {
                Movimiento m =
                    movimientos[indice];

                string sql =
                """
                INSERT INTO tb_det_log
                (
                    master_id,
                    paso,
                    coord_x,
                    coord_y
                )
                VALUES
                (
                    @master,
                    @paso,
                    @x,
                    @y
                );
                """;

                using var cmd =
                    new NpgsqlCommand(
                        sql,
                        conexion,
                        transaccion
                    );

                cmd.Parameters.AddWithValue(
                    "@master",
                    masterId
                );

                cmd.Parameters.AddWithValue(
                    "@paso",
                    m.Paso
                );

                cmd.Parameters.AddWithValue(
                    "@x",
                    m.X
                );

                cmd.Parameters.AddWithValue(
                    "@y",
                    m.Y
                );

                cmd.ExecuteNonQuery();

                indice++;
            }

            transaccion.Commit();
        }
        catch
        {
            transaccion.Rollback();
            throw;
        }
    }


public void MostrarUltimosMovimientos(int cantidad)
{
    using var conexion =
        new NpgsqlConnection(connectionString);

    conexion.Open();

    string sql =
    """
    SELECT
        paso,
        coord_x,
        coord_y
    FROM tb_det_log
    ORDER BY id DESC
    LIMIT @cantidad;
    """;

    using var cmd =
        new NpgsqlCommand(sql, conexion);

    cmd.Parameters.AddWithValue(
        "@cantidad",
        cantidad
    );

    using var reader =
        cmd.ExecuteReader();

    Console.WriteLine();
    Console.WriteLine("ULTIMOS MOVIMIENTOS");
    Console.WriteLine("-------------------");

    while (reader.Read())
    {
        Console.WriteLine(
            $"Paso: {reader.GetInt32(0)} | " +
            $"X: {reader.GetInt32(1)} | " +
            $"Y: {reader.GetInt32(2)}"
        );
    }
}
}