using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Net.Http;

namespace TP_Final_Banco
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string datos = "";
            string datos2= "";
            try
            {
                HttpClient client = new HttpClient();
                datos = await client.GetStringAsync("https://dolarapi.com/v1/dolares");
                datos2 = await client.GetStringAsync("https://dolarapi.com/v1/cotizaciones");
            }
            catch (Exception ex)
            {

                Console.WriteLine($"Error al obtener los datos: {ex.Message}");
            }
            try
            {
                List<Cotizacion> cotizaciones = JsonSerializer.Deserialize<List<Cotizacion>>(datos2);
                List<Dolar> dolar = JsonSerializer.Deserialize<List<Dolar>>(datos);
                Cotizacion euro = cotizaciones.FirstOrDefault(c => c.nombre == "Euro");
                Cotizacion real = cotizaciones.FirstOrDefault(c => c.nombre == "Real Brasileño");
                Dolar dolarOficial = dolar.FirstOrDefault(d => d.nombre == "Oficial");
                Banco miBanco = new Banco { Nombre = "Banco Ejemplo", Cuit = 30123456789, Clientes = new List<Cliente>(), Empleados = new List<Empleado>() };
                Cliente cliente1 = new Cliente
                {
                    Nombre = "Juan",
                    Apellido = "Pérez",
                    Dni = 1,
                    Email = "juanp@lalala.com",
                    FechaNacimiento = new DateTime(1990, 1, 1),
                    Direccion = new Direccion("Calle Falsa", 123, "Ciudad", "Provincia"),
                    Contraseña = 1234,
                    Sueldo = 6000000,
                    CajaAhorroPesos = new CajaAhorroPesos(),
                    CajaAhorroDolares = new CajaAhorroDolares(),
                };
                cliente1.CajaAhorroPesos.MontoPesos = cliente1.Sueldo;
                cliente1.CajaAhorroDolares.MontoDolares = 1000;
                miBanco.Clientes.Add(cliente1);

                Empleado emp1 = new Empleado("Ana", "Gomez", 12345678, new DateTime(1979, 04, 30), 
                                new Direccion("Falsa", 833, "Lala", "Bahia Blanca"), "ana@gmail.com",
                                12345, 4000000, 27000, puestos.AsesorFinanciero);
                Empleado emp2 = new Empleado("Pedro", "Gonzalez", 87654321, new DateTime(1986, 02, 20),
                                new Direccion("Moreno", 231, "Rosario", "Santa Fe"), "pedro@gmail.com",
                                12345, 6000000, 26000, puestos.Gerente);
                Empleado emp3 = new Empleado("Marta", "Rodríguez", 34567890, new DateTime(1990, 11, 25),
                                new Direccion("Calle Esperanza", 456, "Rosario", "Santa Fe"), "marta@email.com",
                                11223, 4800000, 25000, puestos.Cajero);
                Empleado emp4 = new Empleado("Javier", "Pérez", 45678901, new DateTime(1985, 07, 05),
                                new Direccion("Bulevar Central", 789, "Córdoba", "Córdoba"), "javier@email.com",
                                33445, 6200000, 24000, puestos.Supervisor);
                Empleado emp5 = new Empleado("Sofía", "González", 56789012, new DateTime(1993, 02, 18),
                                new Direccion("Av. del Sol", 321, "Mendoza", "Mendoza"), "sofia@email.com",
                                55667, 4700000, 23000, puestos.AsesorFinanciero);
                Empleado emp6 = new Empleado("Ricardo", "Martínez", 67890123, new DateTime(1978, 09, 30),
                                new Direccion("Paseo de la Luna", 654, "La Plata", "Buenos Aires"), "ricardo@email.com",
                                77889, 5300000, 22000, puestos.Administrador);

                miBanco.Empleados.Add(emp1);
                miBanco.Empleados.Add(emp2);
                miBanco.Empleados.Add(emp3);
                miBanco.Empleados.Add(emp4);
                miBanco.Empleados.Add(emp5);
                miBanco.Empleados.Add(emp6);

                string opcion;

                do
                {
                    Console.Clear();
                    Console.WriteLine($"Bienvenido a {miBanco.Nombre}");
                    Console.WriteLine("Seleccione su tipo de usuario:");
                    Console.WriteLine("1. Cliente");
                    Console.WriteLine("2. Empleado");
                    Console.WriteLine("3. Salir");

                    opcion = Console.ReadLine();

                    switch (opcion)
                    {
                        case "1":
                            ClienteMenu(miBanco, dolarOficial, euro, real);
                            break;
                        case "2":
                            EmpleadoMenu(miBanco);
                            break;
                        case "3":
                            Console.Clear();
                            Console.WriteLine("¡Hasta la próxima!");
                            Console.ReadKey();
                            break;
                        default:
                            Console.WriteLine("Opción inválida. Por favor, intente nuevamente.");
                            break;
                    }

                } while (opcion != "3");

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.ReadKey();
            }
        }

        static void ClienteMenu(Banco miBanco, Dolar dolar, Cotizacion euro, Cotizacion real)
        {
            Console.Clear();
            Console.WriteLine("Seleccione una opción:");
            Console.WriteLine("1. Iniciar sesión");
            Console.WriteLine("2. Registrarse");
            Console.WriteLine("3. Volver atras");

            string opcion = Console.ReadLine();

            if (opcion == "1")
            {
                Console.Clear();
                if (miBanco.IniciarSesion(out Cliente cliente))
                {
                    InicioCliente(cliente, dolar, euro, real);
                }
                else
                {
                    ClienteMenu(miBanco, dolar, euro, real);
                }

            }
              else if (opcion == "2")
                {
                    Console.Clear();
                    Cliente nuevoCliente = new Cliente();
                    nuevoCliente.Registrarse(miBanco);
                    ClienteMenu(miBanco, dolar, euro, real);
                }
              else if (opcion == "3")
                {
                    return;
                }
              else
              {
                  Console.WriteLine("Opción inválida.");
                  ClienteMenu(miBanco, dolar, euro, real);
              }
        }
        static void EmpleadoMenu(Banco miBanco)
        {
            Validaciones validaciones = new Validaciones();
            Console.Clear();
            if (miBanco.IniciarSesion(out Empleado empleado))
            {
                InicioEmpleado(empleado, miBanco);
            }
            else
            {
                string respuesta;
                do
                {
                    respuesta = validaciones.validarString("Desea volver al menú principal? (y/n): ");
                    Console.Clear();
                    if (respuesta == "y")
                    {
                        return;                      
                    }
                    else if (respuesta == "n")
                    {
                        EmpleadoMenu(miBanco);
                    }
                    else
                    {
                        Console.WriteLine("Opcion inválida.");
                    }

                } while (respuesta != "y" && respuesta != "n");
            }
        }
        static void InicioCliente(Cliente cliente, Dolar dolar, Cotizacion euro, Cotizacion real)
        {
            string opcion;
            do
            {
                Console.Clear();
                Console.WriteLine($"Bienvenido, {cliente.ObtenerNombreCompleto()}");
                Console.WriteLine("Seleccione una opción:");
                Console.WriteLine("1. Caja de ahorro en pesos");
                Console.WriteLine("2. Caja de ahorro en dólares");
                Console.WriteLine("3. Ingresar dinero");
                Console.WriteLine("4. Extracción");
                Console.WriteLine("5. Comprar USD");
                Console.WriteLine("6. Ver cotizaciones");
                Console.WriteLine("7. Salir");

                opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("Caja de ahorro en pesos:");
                        Console.WriteLine($"Saldo: ${cliente.CajaAhorroPesos.MontoPesos}");
                        Console.ReadKey();
                        break;
                    case "2":
                        Console.Clear();
                        Console.WriteLine("Caja de ahorro en dolares:");
                        Console.WriteLine($"Saldo: USD${cliente.CajaAhorroDolares.MontoDolares}");
                        Console.ReadKey();
                        break;
                    case "3":
                        Console.Clear();
                        cliente.IngresarDinero();
                        Console.ReadKey();
                        break;
                    case "4":
                        Console.Clear();
                        Console.WriteLine("Seleccione la caja para retirar: ");
                        Console.WriteLine("1. Caja de ahorro en pesos");
                        Console.WriteLine("2. Caja de ahorro en dólares");
                        string opcionRetiro = Console.ReadLine();
                        if (opcionRetiro == "1" || opcionRetiro == "2")
                        {
                            cliente.RetirarEfectivo(opcionRetiro);
                        }else
                        {
                            Console.WriteLine("Opción inválida, intente nuevamente.");
                            Console.ReadKey();
                        }
                        break;
                    case "5":
                        Console.Clear();
                        cliente.ComprarDolares(dolar);
                        Console.ReadKey();
                        break;
                    case "6":
                        Console.Clear();
                        Console.WriteLine($"Cotizaciones actuales ({DateTime.Now}):");
                        Console.WriteLine($"Dólar Oficial: ${dolar.venta}");
                        Console.WriteLine($"Euro: ${euro.venta}");
                        Console.WriteLine($"Real Brasileño: ${real.venta}");
                        Console.ReadKey();
                        break;
                    case "7":
                        Console.Clear();
                        Console.WriteLine("Sesión cerrada. Volviendo al menú principal...");
                        Console.ReadKey();
                        return;
                    default:
                        Console.Clear();
                        Console.WriteLine("Opción inválida, intente nuevamente.");
                        break;
                }
            } while (opcion != "7");
        }
        static void InicioEmpleado(Empleado empleado, Banco miBanco)
        {
            string opcion;
            do
            {
                Console.Clear();
                Console.WriteLine($"Bienvenido, {empleado.ObtenerNombreCompleto()}");
                Console.WriteLine("Seleccione una opción:");
                Console.WriteLine("1. Ver lista de clientes");
                Console.WriteLine("2. Dar de baja cliente");
                Console.WriteLine("3. Salir");

                opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Clear();
                        miBanco.MostrarListaClientes();
                        Console.ReadKey();
                        break;
                    case "2":
                        Console.Clear();
                        empleado.DarDeBajaCLiente(miBanco);
                        Console.ReadKey();
                        break;
                    case "3":
                        Console.Clear();
                        Console.WriteLine("Sesión cerrada. Volviendo al menú principal...");
                        Console.ReadKey();
                        return;
                    default:
                        Console.WriteLine("Opción inválida, intente nuevamente.");
                        break;
                }
            } while (opcion != "3");
        }
    }
}
