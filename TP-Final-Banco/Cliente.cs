using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_Final_Banco
{
    internal class Cliente : Persona
    {
        private bool _vip;
        private CajaAhorroPesos _cajaAhorroPesos;
        private CajaAhorroDolares _cajaAhorroDolares;

        public Cliente()
        {
            this._cajaAhorroPesos = new CajaAhorroPesos();
            this._cajaAhorroDolares = new CajaAhorroDolares();
        }

        public bool Vip
        {
            get
            {
                if (this.Sueldo >= 5000000)
                {
                    this._vip = true;
                }
                else
                {
                    this._vip = false;
                }

                return this._vip;
            }
        }
        public CajaAhorroPesos CajaAhorroPesos
        {
            get { return this._cajaAhorroPesos; }
            set { this._cajaAhorroPesos = value; }
        }
        public CajaAhorroDolares CajaAhorroDolares
        {
            get { return this._cajaAhorroDolares; }
            set { this._cajaAhorroDolares = value; }
        }
        public void RetirarEfectivo(string opcion)
        {
            Validaciones validaciones = new Validaciones();
            if (opcion == "1")
            {
                Console.WriteLine($"Saldo disponible en pesos: {this.CajaAhorroPesos.MontoPesos}");
                float retiro = validaciones.validarNumFloat("Ingrese el monto a retirar en pesos: ");
                if (retiro <= this.CajaAhorroPesos.MontoPesos && retiro >= 0)
                {
                    this.CajaAhorroPesos.MontoPesos -= retiro;
                    Console.WriteLine($"Retiro exitoso. Nuevo saldo en pesos: {this.CajaAhorroPesos.MontoPesos}");
                } else
                {
                    Console.WriteLine("Fondos insuficientes para retirar esa cantidad en pesos.");
                }
                Console.ReadKey();
            } else if (opcion == "2")
            {
                Console.WriteLine($"Saldo disponible en dolares: USD${this.CajaAhorroDolares.MontoDolares}");
                float retiro = validaciones.validarNumFloat("Ingrese el monto a retirar en dolares: ");
                if (retiro <= this.CajaAhorroDolares.MontoDolares && retiro >= 0)
                {
                    this.CajaAhorroDolares.MontoDolares -= retiro;
                    Console.WriteLine($"Retiro exitoso. Nuevo saldo en dolares: USD${this.CajaAhorroDolares.MontoDolares}");
                }
                else
                {
                    Console.WriteLine("Fondos insuficientes para retirar esa cantidad en dolares.");
                }
                Console.ReadKey();
            }
        }
        public void IngresarDinero()
        {
            Validaciones validaciones = new Validaciones();
            float deposito = validaciones.validarNumFloat("Ingrese el monto a depositar en pesos: ");
            if (deposito < 0)
            {
                Console.WriteLine("El monto a depositar no puede ser negativo.");
                return;
            }
            this.CajaAhorroPesos.MontoPesos += deposito;
            Console.WriteLine($"Nuevo saldo en pesos: ${this.CajaAhorroPesos.MontoPesos}");
        }
        public void Registrarse(Banco miBanco)
        {
            Validaciones validaciones = new Validaciones();
            Console.WriteLine("=== REGISTRAR USUARIO ===");

            this.Nombre = validaciones.validarSoloString("Ingrese su nombre: ");
            this.Apellido = validaciones.validarSoloString("Ingrese su apellido: ");
            this.Email = validaciones.validarString("Ingrese su email: ");

            try
            {
                string calle = validaciones.validarString("Ingrese su Calle: ");
                int numero = validaciones.validarEntero("Ingrese su Número: ");
                string localidad = validaciones.validarString("Ingrese su Localidad: ");
                string provincia = validaciones.validarSoloString("Ingrese su Provincia: ");

                this.Direccion = new Direccion(calle, numero, localidad, provincia);

            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.ToString());
            }

            this.FechaNacimiento = validaciones.validarDateTime("Ingrese su fecha de nacimiento (dd/mm/yyyy): ");
            this.Sueldo = validaciones.validarNumFloat("Ingrese su sueldo: ");
            this.CajaAhorroPesos.MontoPesos = this.Sueldo;
            long dni;
            do
            {
                dni = validaciones.validarNumLong("Ingrese su DNI: ");
                if (dni.ToString().Length != 8)
                {
                  Console.Write("El dni debe tener entre 8 dígitos. Intente nuevamente: ");
                }
            } while (dni.ToString().Length != 8);
            this.Dni = dni;

            int contraseña;
            do
            {
                contraseña = validaciones.validarEntero("Ingrese su contraseña (4-8 dígitos): ");
                if (contraseña.ToString().Length < 4 && contraseña.ToString().Length > 8)
                    Console.Write("La contraseña debe tener entre 4 y 8 dígitos. Intente nuevamente: ");

            } while (contraseña.ToString().Length < 4 && contraseña.ToString().Length > 8);
            this.Contraseña = contraseña;
            this.CajaAhorroDolares.MontoDolares = 0;

            bool existente = miBanco.Clientes.Any(c => c.Dni == this.Dni);
            if (!existente)
            {
                miBanco.Clientes.Add(this);
                Console.WriteLine("Cliente registrado exitosamente.");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("Ya existe un cliente con ese DNI.");
            }
        }
        public void ComprarDolares(Dolar dolar)
        {
            Validaciones validaciones = new Validaciones();
            Console.Clear();
            Console.WriteLine($"{dolar.moneda} {dolar.nombre} - ${dolar.venta}");
            Console.WriteLine($"Saldo disponible: ${this.CajaAhorroPesos.MontoPesos}");
            float compraDolar = validaciones.validarNumFloat("Ingrese el monto en pesos de dolares a comprar: ");
            float totalUsd = compraDolar / dolar.venta;
            Console.WriteLine($"Monto a comprar: USD${totalUsd}");

            string respuesta;
            do
            {
                respuesta = validaciones.validarString("¿Desea continuar con la compra? (y/n): ").ToLower();
                switch (respuesta)
                {
                    case "y":
                        if (compraDolar <= this.CajaAhorroPesos.MontoPesos && compraDolar >= 0)
                        {
                            this.CajaAhorroPesos.MontoPesos -= compraDolar;
                            this.CajaAhorroDolares.MontoDolares += totalUsd;
                            Console.WriteLine($"Compra exitosa. Nuevo saldo en dólares: USD${this.CajaAhorroDolares.MontoDolares}");
                        }
                        else
                            Console.WriteLine("Fondos insuficientes.");
                        break;
                    case "n":
                        Console.WriteLine("Compra cancelada.");
                        return;
                    default:
                        Console.WriteLine("Respuesta no válida. Ingrese 'y' para continuar o 'n' para cancelar.");
                        break;
                }
            } while (respuesta != "y" && respuesta != "n");
        }
        public override void MostrarDatos()
        {
            Console.WriteLine($"Nombre y Apellido: {this.ObtenerNombreCompleto()}");
            Console.WriteLine($"DNI: {this.Dni}");
            Console.WriteLine($"Fecha de Nacimiento: {this.FechaNacimiento.ToShortDateString()}");
            Console.WriteLine($"Edad: {this.Edad} años");
            Console.WriteLine($"Dirección: {this.Direccion.ObtenerDireccionCompleta()}");
            Console.WriteLine($"Email: {this.Email}");
            Console.WriteLine($"Sueldo: ${this.Sueldo}");
            Console.WriteLine($"VIP: {(this.Vip ? "Es vip" : "No es vip")}");
            Console.WriteLine($"Saldo en Caja de Ahorro en Pesos: ${this.CajaAhorroPesos.MontoPesos}");
            Console.WriteLine($"Saldo en Caja de Ahorro en Dólares: USD${this.CajaAhorroDolares.MontoDolares}");
            Console.WriteLine();
        }
    }
}
