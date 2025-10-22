using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Registro_y_cálculo_de_compras_de_productos
{
    internal class Program
    {
        static string nombreDeProducto()
        {
            Console.Write("Ingrese el nombre del producto: ");
            return Console.ReadLine();
        }

        static int cantidad()
        {
            Console.Write("Ingrese la cantidad comprada: ");
            return int.Parse(Console.ReadLine());
        }

        static double PrecioUnitario()
        {
            Console.Write("Ingrese el precio unitario: ");
            return double.Parse(Console.ReadLine());
        }

        static void Main(string[] args)
        {
            Console.WriteLine("==== REGISTRO DE VENTAS ====");
            string continuar = "S";
            double total = 0;


            string productoMasVendido = "";
            int cantidadMasVendida = 0;

            string productoMasCaro = "";
            double precioMasCaro = 0;


            while (continuar == "S" || continuar == "s")
            {
                string nombre = nombreDeProducto();
                int cant = cantidad();
                double precio = PrecioUnitario();

                double subtotal = cant * precio;
                total = total + subtotal;


                if (cant > cantidadMasVendida)
                {
                    cantidadMasVendida = cant;
                    productoMasVendido = nombre;
                }


                if (precio > precioMasCaro)
                {
                    precioMasCaro = precio;
                    productoMasCaro = nombre;
                }

                Console.WriteLine("Subtotal por " + nombre + ": S/ " + subtotal);

                Console.Write("¿Desea ingresar otro producto? (S/N): ");
                continuar = Console.ReadLine();
            }

            Console.WriteLine("\n---- RESUMEN DE LA COMPRA ----");
            Console.WriteLine("Total acumulado antes del descuento: S/ " + total.ToString("F2"));


            double descuento = 0;
            if (total >= 500)
            {
                descuento = total * 0.10;
            }
            else if (total >= 200)
            {
                descuento = total * 0.05;
            }

            double totalConDescuento = total - descuento;


            double tipoCambio = 3.5;
            double totalDolares = totalConDescuento / tipoCambio;
            totalDolares = (int)(totalDolares * 100) / 100.0;



            Console.WriteLine("Descuento aplicado: S/ " + descuento);
            Console.WriteLine("Total después del descuento: S/ " + totalConDescuento.ToString("F2"));
            Console.WriteLine("Importe final en dólares: $ " + totalDolares.ToString("F2"));
            Console.WriteLine("Producto más vendido: " + productoMasVendido + " (Cantidad: " + cantidadMasVendida + ")");
            Console.WriteLine("Producto más caro: " + productoMasCaro + " (Precio unitario: S/ " + precioMasCaro.ToString("F2") + ")");

            Console.WriteLine(" GRACIAS POR SU COMPRA.");
            Console.ReadKey();
        }
    }
}