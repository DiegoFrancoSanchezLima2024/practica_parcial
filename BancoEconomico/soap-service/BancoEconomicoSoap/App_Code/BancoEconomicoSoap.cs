using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.Services;
using MySql.Data.MySqlClient;

/// <summary>
/// Servicio SOAP del Banco Económico para consulta de saldos e historial de movimientos.
/// </summary>
[WebService(Namespace = "http://bancoeconomico.com.bo/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class BancoEconomicoSoap : System.Web.Services.WebService
{
    // Cadena de conexión predeterminada para MySQL en XAMPP
    private readonly string connectionString = "Server=localhost;Database=banco_economico_db;Uid=root;Pwd=;SSL Mode=None;";

    public BancoEconomicoSoap()
    {
    }

    /// <summary>
    /// Consulta el saldo actual de una cuenta bancaria.
    /// </summary>
    [WebMethod]
    public double consultarSaldo(string cuenta)
    {
        double saldo = 0.0;
        
        using (MySqlConnection conn = new MySqlConnection(connectionString))
        {
            string query = "SELECT saldo FROM cuentas WHERE cuenta = @cuenta";
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@cuenta", cuenta);
                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        saldo = Convert.ToDouble(result);
                    }
                    else
                    {
                        throw new Exception("La cuenta ingresada no existe en el Banco Económico.");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al consultar el saldo: " + ex.Message);
                }
            }
        }

        return saldo;
    }

    /// <summary>
    /// Obtiene el historial de movimientos de una cuenta bancaria.
    /// </summary>
    [WebMethod]
    public Movimiento[] historial(string cuenta)
    {
        List<Movimiento> listaMovimientos = new List<Movimiento>();

        using (MySqlConnection conn = new MySqlConnection(connectionString))
        {
            string query = "SELECT fecha, monto FROM movimientos WHERE cuenta = @cuenta ORDER BY fecha DESC";
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@cuenta", cuenta);
                try
                {
                    conn.Open();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Movimiento mov = new Movimiento
                            {
                                fecha = reader.GetDateTime("fecha").ToString("yyyy-MM-dd HH:mm:ss"),
                                monto = reader.GetDouble("monto")
                            };
                            listaMovimientos.Add(mov);
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al consultar el historial de movimientos: " + ex.Message);
                }
            }
        }

        return listaMovimientos.ToArray();
    }
}

/// <summary>
/// Clase auxiliar para representar los movimientos en el servicio SOAP.
/// </summary>
public class Movimiento
{
    public string fecha { get; set; }
    public double monto { get; set; }

    public Movimiento()
    {
    }
}
