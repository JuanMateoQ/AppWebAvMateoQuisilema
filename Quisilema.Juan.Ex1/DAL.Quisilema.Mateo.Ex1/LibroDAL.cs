using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using EntityLayer.Quisilema.Mateo.Ex1;

namespace DAL.Quisilema.Mateo.Ex1
{
    public class LibroDAL
    {
        private string _connectionString;

        public LibroDAL(string connectionString)
        {
            this._connectionString = connectionString;
        }

        public DataTable Read()
        {
            DataTable dt = new DataTable();
            string query = "SELECT id, titulo, autor, formato, tamano_mb, fecha_adquisicion FROM TBL_LIBRO";

            using (SqlConnection conn = new SqlConnection(this._connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        conn.Open();
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public int Create(Libro libro)
        {
            int filasAfectadas = 0;
            string query = "INSERT INTO TBL_LIBRO (titulo, autor, formato, tamano_mb, fecha_adquisicion) " +
                           "VALUES (@titulo, @autor, @formato, @tamano_mb, @fecha_adquisicion)";

            using (SqlConnection conn = new SqlConnection(this._connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@titulo", libro.titulo);
                    cmd.Parameters.AddWithValue("@autor", libro.autor);
                    cmd.Parameters.AddWithValue("@formato", libro.formato);
                    cmd.Parameters.AddWithValue("@tamano_mb", libro.tamano_mb);
                    cmd.Parameters.AddWithValue("@fecha_adquisicion", libro.fecha_adquisicion);

                    conn.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }

            return filasAfectadas;
        }

        public int Update(Libro libro)
        {
            int filasAfectadas = 0;
            string query = "UPDATE TBL_LIBRO " +
                           "SET titulo = @titulo, " +
                           "    autor = @autor, " +
                           "    formato = @formato, " +
                           "    tamano_mb = @tamano_mb, " +
                           "    fecha_adquisicion = @fecha_adquisicion " +
                           "WHERE id = @id";

            using (SqlConnection conn = new SqlConnection(this._connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", libro.id);
                    cmd.Parameters.AddWithValue("@titulo", libro.titulo);
                    cmd.Parameters.AddWithValue("@autor", libro.autor);
                    cmd.Parameters.AddWithValue("@formato", libro.formato);
                    cmd.Parameters.AddWithValue("@tamano_mb", libro.tamano_mb);
                    cmd.Parameters.AddWithValue("@fecha_adquisicion", libro.fecha_adquisicion);

                    conn.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }

            return filasAfectadas;
        }

        public int Delete(int id)
        {
            int filasAfectadas = 0;
            string query = "DELETE FROM TBL_LIBRO WHERE id = @id";

            using (SqlConnection conn = new SqlConnection(this._connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    conn.Open();
                    filasAfectadas = cmd.ExecuteNonQuery();
                }
            }

            return filasAfectadas;
        }
    }
}
