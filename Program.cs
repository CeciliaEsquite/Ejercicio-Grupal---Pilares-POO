using System;
using System.Collections.Generic;
using Ejercicio_Grupal___Pilares_POO.clases;

class Program
{
    static void Main(string[] args)
    {
        // Lista polimórfica de salas (usamos la clase base Salas)
        List<Salas> salas = new List<Salas>
        {
            new SalaComun("Sala 101", 30, "Edificio A", true),
            new Auditorio("Auditorio Principal", 100, "Edificio B", true),
            new Laboratorio("Lab 1", 25, "Edificio C", 20)
        };

        // Crear eventos
        Evento clase1 = new Clase("Matemática I", DateTime.Now, "10:00 AM");
        Evento conf1 = new Conferencia("Charla IA", DateTime.Now, "2:00 PM");
        Evento practica1 = new Practica("Práctica de Redes", DateTime.Now, "4:00 PM");

        // Reservar salas
        List<Reservas> reservas = new List<Reservas>();
        reservas.Add(salas[0].Reservar(clase1, "Juan Pérez", "Clase importante"));
        reservas.Add(salas[1].Reservar(conf1, "Ana López", "Traer proyector"));
        reservas.Add(salas[2].Reservar(practica1, "Carlos Ruiz", "No olvidar llaves"));

        // Mostrar resumen
        Console.WriteLine("Listado de reservas:\n");
        foreach (var reserva in reservas)
        {
            reserva.MostrarResumen();
        }
    }
}
