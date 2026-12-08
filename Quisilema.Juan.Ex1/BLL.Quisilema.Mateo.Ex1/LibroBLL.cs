using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using EntityLayer.Quisilema.Mateo.Ex1;
using DAL.Quisilema.Mateo.Ex1;

namespace BLL.Quisilema.Mateo.Ex1
{
    public class LibroBLL
    {
        private LibroDAL _libroDAL;

        public LibroBLL(string connectionString)
        {
            this._libroDAL = new LibroDAL(connectionString);
        }

        public DataTable Read()
        {
            return this._libroDAL.Read();
        }

        public int Create(Libro libro)
        {
            if (libro == null)
            {
                throw new ArgumentNullException("libro", "El objeto Libro no puede ser nulo.");
            }

            if (string.IsNullOrEmpty(libro.titulo) || libro.titulo.Trim().Length == 0)
            {
                throw new Exception("El título del libro no puede estar vacío.");
            }

            if (string.IsNullOrEmpty(libro.autor) || libro.autor.Trim().Length == 0)
            {
                throw new Exception("El autor del libro no puede estar vacío.");
            }

            return this._libroDAL.Create(libro);
        }

        public int Update(Libro libro)
        {
            return this._libroDAL.Update(libro);
        }

        public int Delete(int id)
        {
            return this._libroDAL.Delete(id);
        }
    }
}
