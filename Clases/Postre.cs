using System;
using System.Collections.Generic;

namespace SistemaRestaurante
{
    public class Postre : Plato
    {
        public bool ContieneAzucar { get; set; }
        public string TamanioPorcion { get; set; }

        public override string ObtenerDetalle()
        {
            return base.ObtenerDetalle() +
                   $"\nContiene Azúcar: {(ContieneAzucar ? "Sí" : "No")}\nTamaño: {TamanioPorcion}";
        }
    }
}