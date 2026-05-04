namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Problema 1
            string producto = ProductHelper.ObtenerEtiquetaProducto(1, "Azucar", 1100);
            Console.WriteLine(producto);
            string producto2 = ProductHelper.ObtenerEtiquetaProducto(13, "Pan", 500);
            Console.WriteLine(producto2);

            //Problema 2
            string venta1 = Problema2.CrearResumenVenta(1, "Azucar", 2, 1100);
            Console.WriteLine(venta1);
            string venta2 = Problema2.CrearResumenVenta(2, "Pan", 0, 500);
            Console.WriteLine(venta2);

            //Problema 3
            Product p = new Product();
            p.SetDescription("Original");
            string resultado = Problema3.CompararCopias(2, p);
            Console.WriteLine(resultado);

            //Problema 4
            double promedio1 = Problema4.CalcularPromedio(8, 9, 10);
            Console.WriteLine(promedio1);
            double promedio2 = Problema4.CalcularPromedio(8, null, 7);
            Console.WriteLine(promedio2);
            double promedio3 = Problema4.CalcularPromedio(null, null, null);
            Console.WriteLine(promedio3);
            double promedio4 = Problema4.CalcularPromedio(6, -2, 16);
            Console.WriteLine(promedio4);

            //Problema 5
            Sale sale1 = new RetailSale();
            sale1.Amount = 2000;
            decimal importe1 = Problema5.ObtenerImporteFinal(sale1);
            Console.WriteLine(importe1);
            Sale sale2 = new WholesaleSale();
            sale2.Amount = 2000;
            decimal importe2 = Problema5.ObtenerImporteFinal(sale2);
            Console.WriteLine(importe2);

            //Problema 6
            string code1 = Problema6.NormalizarCodigoProducto(" ab 123 x ");
            Console.WriteLine(code1);
            string code2 = Problema6.NormalizarCodigoProducto(null);
            Console.WriteLine(code2);
        }
    }
}
