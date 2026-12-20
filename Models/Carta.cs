using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinalUD2
{
    public class Carta
    {
        public int Id { get; set; }
        public int SetId { get; set; }
        public string SetNombre { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public int Coste { get; set; }
        public string Rareza { get; set; } = string.Empty;
        public string Acabado { get; set; } = string.Empty;
        public int Copias { get; set; }
        public double Precio { get; set; }
    }
}