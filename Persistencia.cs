using Npgsql;

namespace DroneInspection;

public class Persistencia
{
    private readonly string _connectionString;

    public Persistencia(string connectionString)
    {
        _connectionString = connectionString;
    }

    
    public int GuardarEjecucion(int n, int x, int y, IReadOnlyList<(int x, int y)> secuencia)
    {
        int idGenerado = 0;

        
        using (NpgsqlConnection conn = new NpgsqlConnection(_connectionString))
        {
            conn.Open();

            
            using (NpgsqlTransaction trans = conn.BeginTransaction())
            {
                try
                {
                    
                    string sqlMaster =
                        "INSERT INTO tb_master_control (fecha, tamano_n, coord_x, coord_y) " +
                        "VALUES (@fecha, @n, @x, @y) RETURNING id";

                    using (NpgsqlCommand cmdMaster = new NpgsqlCommand(sqlMaster, conn, trans))
                    {
                        cmdMaster.Parameters.AddWithValue("@fecha", DateTime.Now);
                        cmdMaster.Parameters.AddWithValue("@n", n);
                        cmdMaster.Parameters.AddWithValue("@x", x);
                        cmdMaster.Parameters.AddWithValue("@y", y);

                       
                        object? resultado = cmdMaster.ExecuteScalar();
                        idGenerado = Convert.ToInt32(resultado);
                    }

                    
                    string sqlDet =
                        "INSERT INTO tb_det_log (id_master, nro_paso, coord_x, coord_y) " +
                        "VALUES (@idMaster, @paso, @cx, @cy)";

                    int i = 0;                              
                    int cantidadMovimientos = secuencia.Count;

                    while (i < cantidadMovimientos)         
                    {
                        int pasoReal = i;                   

                       
                        int pasoOfuscado;
                        if (pasoReal % 2 == 0)
                            pasoOfuscado = pasoReal * 2;    
                        else
                            pasoOfuscado = -pasoReal;       

                        using (NpgsqlCommand cmdDet = new NpgsqlCommand(sqlDet, conn, trans))
                        {
                            cmdDet.Parameters.AddWithValue("@idMaster", idGenerado);
                            cmdDet.Parameters.AddWithValue("@paso", pasoOfuscado);
                            cmdDet.Parameters.AddWithValue("@cx", secuencia[i].x);
                            cmdDet.Parameters.AddWithValue("@cy", secuencia[i].y);
                            cmdDet.ExecuteNonQuery();
                        }

                        i++;                                
                    }

                    
                    trans.Commit();
                }
                catch
                {
                    
                    trans.Rollback();
                    throw;
                }
            }
        }

        return idGenerado;
    }

   
    public List<(int pasoReal, int x, int y)> ObtenerUltimos5(int idMaster)
    {
        var resultados = new List<(int pasoReal, int x, int y)>();

        string sql =
            "SELECT nro_paso, coord_x, coord_y " +
            "FROM tb_det_log " +
            "WHERE id_master = @idMaster " +
            "ORDER BY id DESC LIMIT 5";

        using (NpgsqlConnection conn = new NpgsqlConnection(_connectionString))
        {
            conn.Open();

            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@idMaster", idMaster);

                
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int pasoOfuscado = reader.GetInt32(0);
                        int x            = reader.GetInt32(1);
                        int y            = reader.GetInt32(2);

                        
                        int pasoReal;
                        if (pasoOfuscado < 0)
                            pasoReal = -pasoOfuscado;       
                        else
                            pasoReal = pasoOfuscado / 2;    

                        resultados.Add((pasoReal, x, y));
                    }
                }
            }
        }

        return resultados;
    }
}
