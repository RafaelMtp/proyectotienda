using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using POJOS;

namespace DATOS
{
    public class clsDaoProductos
    {
        public clsProductos ObtenerProductoPorCodigo(string codigoBarras)
        {
            clsProductos p = null;

            using (var con = clsConexion.ObtenerConexion())
            {
                con.Open();
                string sql = "SELECT * FROM productos WHERE codigo_barras = @codigo";
                using (var cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@codigo", codigoBarras);
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            p = new clsProductos
                            {
                                Id = dr.GetInt32("id"),
                                CodigoBarras = dr.GetString("codigo_barras"),
                                Nombre = dr.GetString("nombre"),
                                Descripcion = dr.GetString("descripcion"),
                                Categoria = dr.GetString("categoria"),
                                Precio = dr.GetDecimal("precio"),
                                Stock = dr.GetInt32("stock"),
                                Proveedor = dr.GetString("proveedor"),
                                Descontinuado = dr.GetBoolean("descontinuado")
                            };
                        }
                    }
                }
            }
            return p;
        }

        public bool DescontinuarProducto(int id)
        {
            using (var con = clsConexion.ObtenerConexion())
            {
                con.Open();
                using (var trans = con.BeginTransaction())
                {
                    try
                    {
                        string sql = "UPDATE productos SET descontinuado = TRUE WHERE id = @id";
                        using (var cmd = new MySqlCommand(sql, con, trans))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }

                        trans.Commit();
                        return true;
                    }
                    catch
                    {
                        trans.Rollback();
                        return false;
                    }
                }
            }
        }
    }
}
