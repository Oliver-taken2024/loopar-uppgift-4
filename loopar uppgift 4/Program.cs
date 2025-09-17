using System.Diagnostics;

namespace loopar_uppgift_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>();
            list.Add(1);
            list.Add(2);
            list.Add(3);
            list.Add(4);
            list.Add(5);
            list.Add(6);
            list.Add(7);
            List<int> jämna = new List<int>(); //använder google men jag för står att jag måste göra en ny lista så jag kan lägga till de jämna nummern när jag gör loopen

            foreach (int i in list) 
            { 
                if (i % 2 == 0)
                {
                    jämna.Add(i);
                }
            }
            jämna.ForEach (jämna => Console.WriteLine(jämna));//jag tror denna gör att för varje tal i listan så skriver den ut ett tal tills listan är mindre än eller lika med hur många gånger writeline körs


        }
    }
}
