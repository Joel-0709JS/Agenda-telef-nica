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
        private List<Contacto> contactos = new List<Contacto>();

        public void AgregarContacto(Contacto c) => contactos.Add(c);

        public Contacto BuscarContacto(string nombre) =>
            contactos.FirstOrDefault(c => c.Nombre == nombre);

        public void EliminarContacto(string nombre)
        {
            var contacto = BuscarContacto(nombre);
            if (contacto != null) contactos.Remove(contacto);
        }

        public void MostrarContactos()
        {
            foreach (var c in contactos) Console.WriteLine(c);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Agenda agenda = new Agenda();

            agenda.AgregarContacto(new Contacto("Joel", "0999999999", "joel@example.com"));
            agenda.AgregarContacto(new Contacto("Ana", "0988888888", "ana@example.com"));

            Console.WriteLine("Contactos registrados:");
            agenda.MostrarContactos();

            Console.WriteLine("\nBuscando a Ana:");
            var encontrado = agenda.BuscarContacto("Ana");
            Console.WriteLine(encontrado != null ? encontrado.ToString() : "No encontrado");

            Console.WriteLine("\nEliminando a Joel...");
            agenda.EliminarContacto("Joel");
            agenda.MostrarContactos();
        }
    }
}

