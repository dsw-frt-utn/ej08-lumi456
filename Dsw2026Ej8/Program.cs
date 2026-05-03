namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string producto = ProductHelper.ObtenerEtiquetaProducto(1, "Azucar", 1100);
            Console.WriteLine(producto);
            string producto2 = ProductHelper.ObtenerEtiquetaProducto(13, "Pan", 500);
            Console.WriteLine(producto2);
        }
    }
}
