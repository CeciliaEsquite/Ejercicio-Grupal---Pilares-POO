using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Grupal___Pilares_POO.clases
{
    internal class Reservas
    {
        public enum EstadoReserva
        {
            Confirmada,
            Rechazada
        }
        
            public Evento Evento { get; private set; }
            public Salas SalaReservada { get; private set; }

            private string organizador;      // Encapsulado
            private string notasPrivadas;    // Encapsulado

            public EstadoReserva Estado { get; private set; }

            public Reservas(Evento evento, Salas sala, string organizador, string notasPrivadas, EstadoReserva estado)
            {
                Evento = evento;
                SalaReservada = sala;
                this.organizador = organizador;
                this.notasPrivadas = notasPrivadas;
                Estado = estado;
            }

            public void MostrarResumen()
            {
                Console.WriteLine($"Evento: {Evento.Nombre} ({Evento.TipoEvento()}), Sala: {SalaReservada.Nombre}, Estado: {Estado}");
            }
        }
    }
