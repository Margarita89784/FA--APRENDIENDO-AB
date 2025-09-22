using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APRENDIENDO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Declaramos variables
            string TipoPago, TipoTarjeta;
            int Cantidad;
            double PrecioUnitario, MontoPagar, PorcentajeDescuento = 0, PorcentajeIncremento = 0, Incremento = 0, Descuento = 0, total = 0;

            //Ingresamo los datos
            Console.Write("INGRESE EL TIPO DE PAGO: ");
            TipoPago = Console.ReadLine().ToUpper();

            Console.Write("INGRESE LA CANTIDAD DE PRODUCTOS: ");
            Cantidad = Convert.ToInt32(Console.ReadLine());

            Console.Write("INGRESE EL PRECIO UNITARIO DE PRODUCTOS: ");
            PrecioUnitario = Convert.ToDouble(Console.ReadLine());

            MontoPagar = Cantidad * PrecioUnitario;

            //Estructura condicional Múltiple
            switch (TipoPago)
            {
                case "EFECTIVO":
                    PorcentajeDescuento = 0.07;
                    Descuento = MontoPagar * PorcentajeDescuento;
                    break;

                case "TARJETA":
                    Console.Write("INGRESE EL TIPO TARJETA: ");
                    TipoTarjeta = Console.ReadLine().ToUpper();

                    if (TipoTarjeta == "DEBITO" && Cantidad > 10)
                    {
                        PorcentajeDescuento = 0.05;
                        Descuento = MontoPagar * PorcentajeDescuento;
                    }
                    else
                    {
                        if (TipoTarjeta == "CREDITO")
                        {
                            PorcentajeIncremento = 0.05;
                            Incremento = MontoPagar * 0.05;
                        }
                    }
                    break;

                case "TRANSFERENCIA":
                    if (MontoPagar > 100)
                    {
                        Descuento = 10;
                    }
                    break;

                default:
                    Console.Write("INGRESÓ UN TIPO DE PAGO NO VALIDO");
                    break;
            }

            if (Incremento > 0)
            {
                total = MontoPagar + Incremento;
                Console.WriteLine("EL MONTO A PAGA ES: " + MontoPagar);
                Console.WriteLine("EL INCREMENTO ES: " + Incremento);
                Console.WriteLine("EL TOTAL A PAGAR ES: " + total);
            }
            else
            {
                total = MontoPagar - Descuento;
                Console.WriteLine("EL MONTO A PAGA ES: " + MontoPagar);
                Console.WriteLine("EL DESCUENTO ES: " + Descuento);
                Console.WriteLine("EL TOTAL A PAGAR ES: " + total);
            }
        }
    }
}
