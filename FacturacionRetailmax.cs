public class FacturacionRetailmax
{
    public static void Main( string[] args)
    {
        Console.WriteLine("============================");
        Console.WriteLine("    RETAILMAX - APP SCAN    ");
        Console.WriteLine("============================");
        string codigo, nombre;
        int cantidad, numProductos = 0;
        double precioUnitario, subtotalProducto, totalBruto = 0;
        double montoDescuento, montoIGV, totalFinal;
        // Estrucutta repetitiva
        do
        {
            Console.WriteLine("Codigo de producto (0 para finaizar): ");
            codigo = Console.ReadLine();
            // Condicional
            if(codigo != "0")
            {
                Console.WriteLine("Nombre del producto: ");
                nombre = Console.ReadLine();

                Console.WriteLine("Ingrese cantidad requerida: ");
                cantidad = int.Parse(Console.ReadLine());

                Console.WriteLine("Precio unitario: ");
                precioUnitario =double.Parse(Console.ReadLine());

                // Llamada a funcion
                subtotalProducto = CalcularSubtotal(cantidad, precioUnitario);
                totalBruto = totalBruto + subtotalProducto;
                numProductos = numProductos + 1;

                 // F2 mestra la cadena con 2 decimales
                Console.WriteLine("Subtotal: S/ " + subtotalProducto.ToString("F2"));
            }
        } while(codigo != "0");

        // Calculos finales
        montoDescuento = calcularDescuento(totalBruto);
        montoIGV = calcularIGV(totalBruto - montoDescuento);
        totalFinal = (totalBruto - montoDescuento + montoIGV);
        // Mostrar los resulatdos
        MostrarTicket(numProductos,totalBruto, montoDescuento, montoIGV, totalFinal);
    }

    public static double CalcularSubtotal(int _cantidad, double _precioUnitario)
    {
        double subtotal;
        subtotal = _cantidad * _precioUnitario;
        return subtotal;
    }
    public static double calcularDescuento(double _montoTotal)
    {    
        double descuento;
        if(_montoTotal > 300)
        {
            descuento = _montoTotal * 0.10;     
        } else if(_montoTotal > 150)
        {
            descuento = _montoTotal * 0.05;
        }
        else
        {
            descuento = 0;
        }
        return descuento;
    }

    public static double calcularIGV(double _monto)
    {
        double igv = _monto * 0.18;
        return igv;
    }
    public static void MostrarTicket(double _numProductos, double _totalBruto, double _montoDescuento, double _montoIGV, double _totalFinal)
    {
        Console.WriteLine("=================================================");
        Console.WriteLine("===========TICKET DE COMPRA - RETAILMAX==========");
        Console.WriteLine("=================================================");
        Console.WriteLine("Productos Comprados: " + _numProductos);
        Console.WriteLine("Subtotal Bruto: S/ " + _totalBruto);
        Console.WriteLine("Descuento Aplicado: S/ " + _montoDescuento);
        Console.WriteLine("IGV (18%): S/ " + _montoIGV);
        Console.WriteLine("-------------------------------------------------");
        Console.WriteLine("TOTAL APAGAR: S/ " + _totalFinal);
    }
}
