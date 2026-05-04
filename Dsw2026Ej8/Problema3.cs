using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    internal class Problema3
    {
        public static string CompararCopias(int originalValue, Product product)
        {
            int copiaValor = originalValue;
            copiaValor ++;
            Product copiaProducto = product;
            copiaProducto.SetDescription("Producto Modificado");
            return $"{originalValue}-{copiaValor}-{copiaProducto.GetDescription()}";
        }
    }

    internal class Product
    {
        private string _description;
        public void SetDescription(string description)
        {
            _description = description;
        }
        public string GetDescription()
        {
            return _description;
        }
    }
}
