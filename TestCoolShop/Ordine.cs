using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestCoolShop
{
    internal class Ordine
    {
        public int Id { get; set; }
        public string? articleName { get; set; }
        public int quantity { get; set; }
        public float unitPrice { get; set; }
        public int percentageDiscount { get; set; }
        public string? buyer { get; set; }


        public string FormatStampaCSV()
        {
            return $"{Id}" +
                $";{articleName}" +
                $";{quantity}" +
                $";{unitPrice}" +
                $";{percentageDiscount}" +
                $";{buyer}";
        }


        public static (float totalepiualto, int idordine) TotalePiuAlto(List<Ordine> elenco)
        {
            float totalepiualto = 0;
            int idordine = 0;
            foreach (var prod in elenco)
            {
                float totale = prod.quantity * prod.unitPrice;
                float sconto = totale * prod.percentageDiscount / 100;
                float totaleconSconto = totale - sconto;
                if (totaleconSconto > totalepiualto)
                {
                    totalepiualto = totaleconSconto;
                    idordine = prod.Id;
                }
            }
            return (totalepiualto, idordine);
        }
        public static (int quantitamax, int idordine) QuantitaPiuAlta(List<Ordine> elenco)
        {
            int quantitamax = 0;
            int idordine = 0;
            foreach (var prod in elenco)
            {

                if (quantitamax < prod.quantity)
                {
                    quantitamax = prod.quantity;
                    idordine = prod.Id;
                }
            }
            return (quantitamax, idordine);
        }
        public static (float scontomax, int idordine) ScontoPiuAlto(List<Ordine> elenco)
        {
            float scontomax = 0;
            int idordine = 0;
            foreach (var prod in elenco)
            {
                float totale = prod.quantity * prod.unitPrice;
                float sconto = totale * prod.percentageDiscount / 100;
                if (scontomax < sconto)
                {
                    scontomax = sconto;
                    idordine = prod.Id;
                }
            }
            return (scontomax, idordine);
        }
    }
}

