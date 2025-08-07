using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Ejercicio_Grupal___Pilares_POO.clases.Reservas;

namespace Ejercicio_Grupal___Pilares_POO.clases
{
    abstract class Salas
    {
        public string Nombre { get; set; }
        public int Capacidad { get; set; }
        public string Ubicacion { get; set; }

        protected List<Reservas> reservas = new List<Reservas>();

        public Salas(string nombre, int capacidad, string ubicacion)
        {
            Nombre = nombre;
            Capacidad = capacidad;
            Ubicacion = ubicacion;
        }

        // ✅ Este método es obligatorio para que funcione el override en las subclases
        public abstract Reservas Reservar(Evento evento, string organizador, string notasPrivadas);

        public List<Reservas> ObtenerReservas()
        {
            return reservas;
        }
    }
    

    // SUBCLASES SALA
    class SalaComun : Salas
    {
        public bool TieneProyector { get; set; }

        public SalaComun(string nombre, int capacidad, string ubicacion, bool proyector)
            : base(nombre, capacidad, ubicacion)
        {
            TieneProyector = proyector;
        }

        public override Reservas Reservar(Evento evento, string organizador, string notasPrivadas)
        {
            // Reglas específicas: no se permiten prácticas en SalaComún
            if (evento is Practica)
                return new Reservas(evento, this, organizador, notasPrivadas, EstadoReserva.Rechazada);

            var reserva = new Reservas(evento, this, organizador, notasPrivadas, EstadoReserva.Confirmada);
            reservas.Add(reserva);
            return reserva;
        }
    }

    class Auditorio : Salas
    {
        public bool TieneSonido { get; set; }

        public Auditorio(string nombre, int capacidad, string ubicacion, bool sonido)
            : base(nombre, capacidad, ubicacion)
        {
            TieneSonido = sonido;
        }

        public override Reservas Reservar(Evento evento, string organizador, string notasPrivadas)
        {
            // Solo se permite para conferencias o clases
            if (evento is Practica)
                return new Reservas(evento, this, organizador, notasPrivadas, EstadoReserva.Rechazada);

            var reserva = new Reservas(evento, this, organizador, notasPrivadas, EstadoReserva.Confirmada);
            reservas.Add(reserva);
            return reserva;
        }
    }

    class Laboratorio : Salas
    {
        public int NumeroComputadoras { get; set; }

        public Laboratorio(string nombre, int capacidad, string ubicacion, int computadoras)
            : base(nombre, capacidad, ubicacion)
        {
            NumeroComputadoras = computadoras;
        }

        public override Reservas Reservar(Evento evento, string organizador, string notasPrivadas)
        {
            // Solo se permiten prácticas
            if (!(evento is Practica))
                return new Reservas(evento, this, organizador, notasPrivadas, EstadoReserva.Rechazada);

            var reserva = new Reservas(evento, this, organizador, notasPrivadas, EstadoReserva.Confirmada);
            reservas.Add(reserva);
            return reserva;
        }
    }
}
