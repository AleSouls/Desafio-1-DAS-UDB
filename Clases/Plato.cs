using System;
using System.Collections.Generic;

namespace SistemaRestaurante
{
    public class Plato
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public List<string> Ingredientes { get; set; }

        public Plato()
        {
            Ingredientes = new List<string>();
        }

        public virtual string ObtenerDetalle()
        {
            return $"Nombre: {Nombre}\nPrecio: ${Precio}\nIngredientes: {string.Join(", ", Ingredientes)}";
        }
    }
}