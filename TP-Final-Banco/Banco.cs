using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_Final_Banco
{
    internal class Banco
    {
        private string _nombre;
        private long _cuit;
        private List<Cliente> _clientes;
        private List<Empleado> _empleados;

        public string Nombre
        {
            get { return this._nombre; }
            set { this._nombre = value; }
        }
        public long Cuit
        {
            get { return this._cuit; }
            set { this._cuit = value; }
        }

        public List<Cliente> Clientes
        {
            get { return this._clientes; }
            set { this._clientes = value; }
        }
        public List<Empleado> Empleados
        {
            get { return this._empleados; }
            set { this._empleados = value; }
        }

        public bool IniciarSesion(out Cliente cliente)
        {
            Validaciones validaciones = new Validaciones();
            Console.WriteLine("=== INICIAR SESION CLIENTE ===");
            bool sesionIniciada = false;
            long dni = validaciones.validarNumLong("Ingrese su DNI: ");
            long contraseña = validaciones.validarEntero("Ingrese su contraseña: ");

            cliente = this._clientes.Find(c => c.Dni == dni && c.Contraseña == contraseña);

            if (cliente != null)
            {
                sesionIniciada = true;
            }
            else
            {
                Console.WriteLine("DNI o contraseña incorrectos.");
                Console.ReadKey();
            }
            return sesionIniciada;
        }

        public bool IniciarSesion(out Empleado empleado)
        {
            Validaciones validaciones = new Validaciones();
            Console.WriteLine("=== INICIAR SESION EMPLEADO ===");
            bool sesionIniciada = false;
            long legajo = validaciones.validarEntero("Ingrese su legajo: ");
            int contraseña = validaciones.validarEntero("Ingrese su contraseña: ");

            empleado = this._empleados.Find(e => e.Legajo == legajo && e.Contraseña == contraseña);
            if (empleado != null)
            {
                sesionIniciada = true;
            }
            else
            {
                Console.WriteLine("Legajo o contraseña incorrectos.");
            }
            return sesionIniciada;
        }

        public void MostrarListaClientes()
        {
            if (this.Clientes.Count == 0)
            {
                Console.WriteLine("No hay clientes registrados.");
                return;
            }

            Console.WriteLine("Lista de clientes registrados:");
            foreach (Cliente cliente in this.Clientes)
            {
                cliente.MostrarDatos();
            }
        }

    }
}
