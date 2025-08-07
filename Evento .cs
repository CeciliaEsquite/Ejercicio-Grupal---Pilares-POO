using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ejercicio_Grupal___Pilares_POO.clases;

namespace Ejercicio_Grupal___Pilares_POO.clases
{
    abstract class Evento
    {
        public string Nombre { get; set; }
        public DateTime Fecha { get; set; }
        public string Hora { get; set; }

        public Evento(string nombre, DateTime fecha, string hora)
        {
            Nombre = nombre;
            Fecha = fecha;
            Hora = hora;
        }

        public abstract string TipoEvento();
    }
}
class Clase : Evento
{
    public Clase(string nombre, DateTime fecha, string hora)
        : base(nombre, fecha, hora) { }

    public override string TipoEvento() => "Clase";
}

class Conferencia : Evento
{
    public Conferencia(string nombre, DateTime fecha, string hora)
        : base(nombre, fecha, hora) { }

    public override string TipoEvento() => "Conferencia";
}

class Practica : Evento
{
    public Practica(string nombre, DateTime fecha, string hora)
        : base(nombre, fecha, hora) { }

    public override string TipoEvento() => "Práctica";
}