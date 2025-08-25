using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace TP_Final_Banco
{
    enum puestos
    {
        Gerente,
        Cajero,
        AsesorFinanciero,
        Administrador,
        Supervisor
    }
    internal class Empleado : Persona
    {
        private int _legajo;
        private puestos _puesto;

        public int Legajo
        {
          get { return this._legajo; } 
          set { this._legajo = value; }
        }
        public puestos Puesto
        {
            get { return this._puesto; }
            set { this._puesto = value; }
        }
        public Empleado(string nombre, string apellido, long dni, DateTime fechaNacimiento,Direccion direccion, string email, int contraseña, float sueldo, int legajo, puestos puesto) : base(nombre,apellido,dni, fechaNacimiento, direccion, email, contraseña, sueldo)
        {
            this.Legajo = legajo;
            this.Puesto = puesto;
        }
        public Empleado() 
        {
            this.Nombre =string.Empty;
            this.Apellido =string.Empty;
            this.Dni = 0;
            this.FechaNacimiento = DateTime.MinValue;
            this.Direccion = null;
            this.Email = string.Empty;
            this.Contraseña = 0;
            this.Sueldo = 0;
            this.Legajo = 0;
            this.Puesto = 0;

        }

        public override void MostrarDatos()
        {
            Console.WriteLine($"Nombre y Apellido: {this.ObtenerNombreCompleto()}");
            Console.WriteLine($"DNI: {this.Dni}");
            Console.WriteLine($"Legajo: {this.Legajo}");
            Console.WriteLine($"Fecha de Nacimiento: {this.FechaNacimiento.ToShortDateString()}");
            Console.WriteLine($"Edad: {this.Edad} años");
            Console.WriteLine($"Dirección: {this.Direccion.ObtenerDireccionCompleta()}");
            Console.WriteLine($"Email: {this.Email}");
            Console.WriteLine($"Sueldo: ${this.Sueldo}");
        }

        public void DarDeBajaCLiente(Banco miBanco)
        {
            Validaciones validaciones = new Validaciones();
            long dni = validaciones.validarNumLong("Ingrese el DNI del cliente a dar de baja: ");
            Cliente cliente = miBanco.Clientes.Find(c => c.Dni == dni);
            if (cliente != null)
            {
                string respuesta = validaciones.validarString("Esta seguro que desea eliminar el cliente? (y/n): ");
                do
                {
                    if(respuesta == "y")
                    {
                        miBanco.Clientes.Remove(cliente);
                        Console.WriteLine($"El cliente {cliente.ObtenerNombreCompleto()} con DNI {dni} ha sido dado de baja exitosamente.");
                    } else if(respuesta == "n")
                    {
                        Console.WriteLine("Cancelado.");
                    } else
                    {
                        Console.WriteLine("Respuesta no válida. Ingrese 'y' para continuar o 'n' para cancelar.");
                    }
                } while (respuesta != "y" && respuesta != "n");
            }
            else
            {
                Console.WriteLine($"No se encontró un cliente con el DNI {dni}.");
            }
        }

    }
}
