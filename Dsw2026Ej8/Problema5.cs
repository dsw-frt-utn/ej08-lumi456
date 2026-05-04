using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    internal class Problema5
    {
        public static decimal ObtenerImporteFinal(Sale sale)
        {
            return sale.CalculateTotal();
        }
    }

    internal class Sale
    {
        public decimal Amount { get; set; }
        public virtual decimal CalculateTotal()
        {
            return Amount;
        }
    }

    internal class RetailSale : Sale
    {
        public override decimal CalculateTotal()
        {
            return Amount;
        }
    }

    internal class WholesaleSale : Sale
    {
        public override decimal CalculateTotal()
        {
            decimal descuento = Amount * 0.10m;
            return Amount - descuento;
        }
    }
}
