namespace Parcial.Consola
{ 

 internal class Program
{
    static void Main(string[] args)
    {
        double totalSemestre = 0;
        double totalVentasSemestre = 0;
        double totalUSD = 0;
        double totalEUR = 0;


        for (int mes = 1; mes <= 6; mes++)
        {
            Console.WriteLine($"Mes {mes}: {NombreMes(mes)}");

            double totalMes = 0;
            double totalUsd = 0;
            double totalEur = 0;
            int cantidadVentas = 0;
            int numVenta = 0;
            string respuesta;

            do
            {
                Console.Write("Ingrese el monto de la venta: ");
                double venta;
                bool valido = double.TryParse(Console.ReadLine(), out venta);

                if (valido && ValidarMonto(venta))
                {
                    numVenta++;
                    cantidadVentas++;
                    totalMes += venta;

                    Console.WriteLine($"Venta {numVenta}");
                    Console.WriteLine($"Monto en pesos: {venta}");
                    Console.WriteLine($"Monto en USD: {ConvertirUSD(venta):F2}");
                    Console.WriteLine($"Monto en EUR: {ConvertirEUR(venta):F2}");
                    Console.WriteLine($"Monto en CNY: {ConvertirCNY(venta):F2}");

                    string clasificacion = ClasificarVenta(venta);
                    Console.WriteLine($"Clasificación: {clasificacion}");

                    totalUsd += ConvertirUSD(venta);
                    totalEur += ConvertirEUR(venta);
                }
                else
                {
                    Console.WriteLine("Monto fuera del rango (5000 - 150000) o Ingreso erroneo");
                }

                do
                {
                    Console.Write("¿Desea ingresar otra venta? (S/N): ");
                    respuesta = Console.ReadLine().ToUpper();
                } while (respuesta != "S" && respuesta != "N");

            } while (respuesta == "S");

            Console.WriteLine($"Resumen del mes {NombreMes(mes)}");
            Console.WriteLine($"Cantidad de ventas: {cantidadVentas}");
            Console.WriteLine($"Total en pesos: {totalMes}");
            Console.WriteLine($"Total en USD: {totalUsd:F2}");
            Console.WriteLine($"Total en EUR: {totalEur:F2}");

            if (cantidadVentas > 0)
                Console.WriteLine($"Promedio por venta: {totalMes / cantidadVentas:F2}");
            else
                Console.WriteLine("No se registraron ventas este mes.");

            totalSemestre += totalMes;
            totalVentasSemestre += cantidadVentas;
            totalUSD += totalUsd;
            totalEUR += totalEur;
        }

        
        Console.WriteLine("\nResumen Final del Semestre");
        Console.WriteLine($"Total de ventas: {totalVentasSemestre}");
        Console.WriteLine($"Total en pesos: {totalSemestre}");
        Console.WriteLine($"Total en USD: {totalUSD:F2}");
        Console.WriteLine($"Total en EUR: {totalEUR:F2}");

        if (totalVentasSemestre > 0)
            Console.WriteLine($"Promedio general por venta: {totalSemestre / totalVentasSemestre:F2}");
    }

    static double ConvertirUSD(double pesos) => pesos / 1364.0;
    static double ConvertirEUR(double pesos) => pesos / 1598.2;
    static double ConvertirCNY(double pesos) => pesos / 191.22;

    static string ClasificarVenta(double monto)
    {
        if (monto <= 20000)
            return "Baja";
        else if (monto <= 70000)
            return "Media";
        else
            return "Alta";
    }

    static bool ValidarMonto(double monto)
    {
         return monto >= 5000 && monto <= 150000;
    }

    static string NombreMes(int num)
    {
        return num switch
        {
            1 => "Enero",
            2 => "Febrero",
            3 => "Marzo",
            4 => "Abril",
            5 => "Mayo",
            6 => "Junio",
        };
    }
}
}