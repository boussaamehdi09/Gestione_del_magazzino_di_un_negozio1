namespace Gestione_del_magazzino_di_un_negozio
{
    internal class Program
    {
        static void dDrodotti(string[] nome, double[] prezzo, int[] quantità)
        {
            for (int i = 0; i < nome.Length; i++)
            {
                nome[i] = Console.ReadLine();
                prezzo[i] = Convert.ToDouble(Console.ReadLine());
                quantità[i]=Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("");
            } 
            
        }
        static void Main(string[] args)
        {
            string[] nProdotti = new string[4];
            double[] prezzo = new double[4];
            int[] quantità = new int[4];
        }
    }
}
