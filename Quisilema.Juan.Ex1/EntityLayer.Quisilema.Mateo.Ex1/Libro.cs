using System;
using System.Collections.Generic;
using System.Text;

namespace EntityLayer.Quisilema.Mateo.Ex1
{
    public class Libro
    {
        private int _id;
        private string _titulo;
        private string _autor;
        private string _formato;
        private decimal _tamano_mb;
        private DateTime _fecha_adquisicion;

        public int id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string titulo
        {
            get { return _titulo; }
            set { _titulo = value; }
        }

        public string autor
        {
            get { return _autor; }
            set { _autor = value; }
        }

        public string formato
        {
            get { return _formato; }
            set { _formato = value; }
        }

        public decimal tamano_mb
        {
            get { return _tamano_mb; }
            set { _tamano_mb = value; }
        }

        public DateTime fecha_adquisicion
        {
            get { return _fecha_adquisicion; }
            set { _fecha_adquisicion = value; }
        }

        public Libro()
        {
        }

        public Libro(int id, string titulo, string autor, string formato, decimal tamano_mb, DateTime fecha_adquisicion)
        {
            this._id = id;
            this._titulo = titulo;
            this._autor = autor;
            this._formato = formato;
            this._tamano_mb = tamano_mb;
            this._fecha_adquisicion = fecha_adquisicion;
        }
    }
}
