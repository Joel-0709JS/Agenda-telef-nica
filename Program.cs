using System;
using System.Collections.Generic;
using System.Linq;

namespace AgendaTelefonica
{
    public class Contacto
    {
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }

        public Contacto(string nombre, string telefono, string correo)
        {
            Nombre = nombre;
            Telefono = telefono;
            Correo = correo;
        }

        public override string ToString()
        {
            return $"Nombre: {Nombre}, Teléfono: {Telefono}, Correo: {Correo}";
        }
    }

    public class Agenda
    {
        // Lista dinámica
        private List<Contacto> contactos = new List<Contacto>();

        // Vector (arreglo)
        private Contacto[] contactosIniciales = new Contacto[2];

        public Agenda()
        {
            contactosIniciales[0] = new Contacto("Carlos", "0977777777", "carlos@example.com");
            contactosIniciales[1] = new Contacto("María", "0966666666", "maria@example.com");
        }

        public void MostrarContactosIniciales()
        {
            Console.WriteLine("=== Contactos almacenados en Vector ===");

            foreach (var contacto in contactosIniciales)
            {
                if (contacto != null)
                    Console.WriteLine(contacto);
            }
        }

        public void AgregarContacto(Contacto c)
        {
            contactos.Add(c);
        }

        public Contacto BuscarContacto(string nombre)
        {
            return contactos.FirstOrDefault(c => c.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
        }

        public void EliminarContacto(string nombre)
        {
            var contacto = BuscarContacto(nombre);

            if (contacto != null)
            {
                contactos.Remove(contacto);
                Console.WriteLine("Contacto eliminado correctamente.");
            }
            else
            {
                Console.WriteLine("Contacto no encontrado.");
            }
        }

        public void MostrarContactos()
        {
            Console.WriteLine("=== Contactos almacenados en Lista ===");

            foreach (var c in contactos)
            {
                Console.WriteLine(c);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Agenda agenda = new Agenda();

            agenda.MostrarContactosIniciales();

            agenda.AgregarContacto(
                new Contacto("Joel", "0999999999", "joel@example.com"));

            agenda.AgregarContacto(
                new Contacto("Ana", "0988888888", "ana@example.com"));

            Console.WriteLine("\nContactos registrados:");
            agenda.MostrarContactos();

            Console.WriteLine("\nBuscando a Ana:");
            var encontrado = agenda.BuscarContacto("Ana");

            Console.WriteLine(
                encontrado != null
                ? encontrado.ToString()
                : "No encontrado");

            Console.WriteLine("\nEliminando a Joel...");
            agenda.EliminarContacto("Joel");

            Console.WriteLine("\nLista final:");
            agenda.MostrarContactos();
        }
    }
}﻿
