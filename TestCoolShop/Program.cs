
using System.Globalization;
using System.Text.RegularExpressions;
namespace TestCoolShop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //percorso del file
            string path = @"..\..\..\file\TabOrdini.csv";
            // controllo esistenza file
            if (!File.Exists(path))
            {
                Console.WriteLine("File non trovato.");
                return;
            }

            List<Ordine> elenco = new List<Ordine>();


            // Lettura file con gestione errori
            string testo = File.ReadAllText(path);
            string[] linee = testo.Split('\n');

            for (int i = 0; i < linee.Length; i++)
            {
                string linea = linee[i].Trim();
                // Salta righe vuote
                if (string.IsNullOrEmpty(linea)) continue;

                try
                {
                    string[] dati = linea.Split(',');

                    // Pulisci i dati
                    for (int j = 0; j < dati.Length; j++)
                        dati[j] = dati[j].Trim();

                    var ordine = new Ordine
                    {
                        Id = int.Parse(dati[0]),
                        articleName = dati[1],
                        quantity = int.Parse(dati[2]),
                        unitPrice = float.Parse(dati[3]),
                        percentageDiscount = int.Parse(dati[4]),
                        buyer = dati[5]
                    };

                    elenco.Add(ordine);
                }
                catch (FormatException)
                {
                    Console.WriteLine($"Riga {i + 1}: errore formato");
                }
                catch (IndexOutOfRangeException)
                {
                    Console.WriteLine($"Riga {i + 1}: dati mancanti");
                }
            }
            //stampa del record con totale + alto

            var risultatoTPA = Ordine.TotalePiuAlto(elenco);
            var idTPA = elenco.FirstOrDefault(o => o.Id == risultatoTPA.idordine);
            Console.WriteLine($"Il totale più alto è: {risultatoTPA.totalepiualto} dell'ordine: {idTPA.FormatStampaCSV()}");
            //stampa del record con quantità + alta

            var risultatoQPA = Ordine.QuantitaPiuAlta(elenco);
            var idQPA = elenco.FirstOrDefault(o => o.Id == risultatoQPA.idordine);
            Console.WriteLine($"La quantità più alta è: {risultatoQPA.quantitamax} dell'ordine: {idQPA.FormatStampaCSV()}");
            //stampa del record con sconto + alto

            var risultatoSPA = Ordine.ScontoPiuAlto(elenco);
            var idSPA = elenco.FirstOrDefault(o => o.Id == risultatoSPA.idordine);
            Console.WriteLine($"Lo sconto maggiore è: {risultatoSPA.scontomax} dell'ordine: {idSPA.FormatStampaCSV()}");


        }
    }
}











