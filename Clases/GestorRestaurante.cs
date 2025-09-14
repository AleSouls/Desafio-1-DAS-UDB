using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaRestaurante
{
    public class GestorRestaurante
    {
        private List<Plato> menu;
        private int siguienteId;

        public GestorRestaurante()
        {
            menu = new List<Plato>();
            siguienteId = 1;
        }

        //Crear
        public void AgregarPlato(Plato plato)
        {
            plato.Id = siguienteId++;
            menu.Add(plato);
        }

        //se lee todo
        public List<Plato> ObtenerMenu()
        {
            return menu;
        }

        //leer por numero de id
        public Plato BuscarPlato(int id)
        {
            return menu.Find(p => p.Id == id);
        }

        //Para eliminar
        public bool EliminarPlato(int id)
        {
            var plato = BuscarPlato(id);
            if (plato != null)
            {
                menu.Remove(plato);
                return true;
            }
            return false;
        }

        //EstadisticasssS
        public (int total, int principales, int postres) ObtenerEstadisticas()
        {
            int postres = menu.OfType<Postre>().Count();
            return (menu.Count, menu.Count - postres, postres);
        }
    }
}