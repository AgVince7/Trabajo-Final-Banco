using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_Final_Banco
{
    internal class Validaciones
    {
        public int validarEntero(string mensaje)
        {
            int numero;
            Console.Write(mensaje);
            string cadena = Console.ReadLine();
            while (int.TryParse(cadena, out numero) == false)
            {
                Console.Clear();
                Console.WriteLine("Ingrese solo numeros");
                Console.Write(mensaje);
                cadena = Console.ReadLine();
            }

            return numero;
        }
        public float validarNumFloat(string mensaje)
        {
            float numero;
            Console.Write(mensaje);
            string cadena = Console.ReadLine();
            while (float.TryParse(cadena, out numero) == false)
            {
                Console.Clear();
                Console.WriteLine("Ingrese solo numeros");
                Console.Write(mensaje);
                cadena = Console.ReadLine();
            }

            return numero;
        }

        public decimal validarDecimal()
        {
            decimal numero;
            string cadena = Console.ReadLine();
            while (decimal.TryParse(cadena, out numero) == false)
            {
                Console.WriteLine("Ingrese solo numero flotante");
                cadena = Console.ReadLine();
            }
            return numero;
        }

        public double validarNumDoble()
        {
            double numero;
            string cadena = Console.ReadLine();
            while (double.TryParse(cadena, out numero) == false)
            {
                Console.WriteLine("Ingrese solo numero flotante");
                cadena = Console.ReadLine();
            }
            return numero;
        }

        public short validarNumShort()
        {
            short numero;
            string cadena = Console.ReadLine();
            while (short.TryParse(cadena, out numero) == false)
            {
                Console.WriteLine("Ingrese solo numero flotante");
                cadena = Console.ReadLine();
            }
            return numero;
        }

        public long validarNumLong(string mensaje)
        {
            long numero;
            Console.Write(mensaje);
            string cadena = Console.ReadLine();
            while (long.TryParse(cadena, out numero) == false)
            {
                Console.Clear();
                Console.WriteLine("Ingrese solo numero");
                Console.Write(mensaje);
                cadena = Console.ReadLine();
            }
            return numero;
        }
        public DateTime validarDateTime(string mensaje)
        {
            DateTime numero;
            Console.Write(mensaje);
            string cadena = Console.ReadLine();
            while (DateTime.TryParse(cadena, out numero) == false)
            {
                Console.Clear();
                Console.WriteLine("Ingrese solo el tipo de fecha (dd/mm/yyyy)");
                Console.Write(mensaje);
                cadena = Console.ReadLine();
            }
            return numero;
        }
        public string validarSoloString(string mensaje)
        {
            int numeros = 0;
            Console.Write(mensaje);
            string cadena = Console.ReadLine();
            while (string.IsNullOrEmpty(cadena) == true)
            {
                Console.Clear();
                Console.WriteLine("Este campo no puede estar vacio.");
                Console.Write(mensaje);
                cadena = Console.ReadLine();
            }
            foreach(char c in cadena)
            {
                if (!Char.IsLetter(c) && !Char.IsSeparator(c))
                {
                    numeros++;
                }
            }
            
            if (numeros > 0)
            {
                Console.Clear();
                Console.WriteLine("El campo solo puede contener letras.");
                validarSoloString(mensaje);
            }
            return cadena;
        }

        public string validarString(string mensaje)
        {
            Console.Write(mensaje);
            string cadena = Console.ReadLine();
            while (string.IsNullOrEmpty(cadena) == true)
            {
                Console.Clear();
                Console.WriteLine("Este campo no puede estar vacio.");
                Console.Write(mensaje);
                cadena = Console.ReadLine();
            }
            return cadena;
        }
    }
}
