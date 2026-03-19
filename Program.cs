namespace SortedList_Tuple
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Vali metood:");
            Console.WriteLine("1.SortedList");
            Console.WriteLine("2.Tuple");
            Console.WriteLine("-----------------");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    SortedListMethod();
                    break;
                case 2:
                    TupleMethod();
                    break;
                default:
                    Console.WriteLine("Error");
                    break;
            }
        }
        
        public static void SortedListMethod() 
        {
            SortedList<int, string> toys = new SortedList<int, string>();
            toys.Add(1, "Teddy");
            toys.Add(2, "Lego constructor");
            toys.Add(3, "Barbie");

            Console.WriteLine("SortedList (sorteeritud võtme järgi):");
            foreach (var toy in toys)
            {
                Console.WriteLine($"ID: {toy.Key}, Mänguasi: {toy.Value}");
            }

            //See on võtme järgi sorteerimise kollektsioon.
            //Hoiab paari võti => väärtus.
            //Sisuliselt sõnastikud ja sorteerimine.
        }
        public static void TupleMethod()
        {
            var toy1 = Tuple.Create(1, "Teddy", 9.99);
            var toy2 = Tuple.Create(2, "Lego constructor", 45.5);
            var toy3 = Tuple.Create(3, "Barbie", 25.9);

            Console.WriteLine("Tuple andmed:");
            Console.WriteLine($"ID: {toy1.Item1}, Mänguasi: {toy1.Item2}, Hind: {toy1.Item3}");
            Console.WriteLine($"ID: {toy2.Item1}, Mänguasi: {toy2.Item2}, Hind: {toy2.Item3}");
            Console.WriteLine($"ID: {toy3.Item1}, Mänguasi: {toy3.Item2}, Hind: {toy3.Item3}");
        }
        //Muutumatu konteiner mitme väärtuse hoidmiseks.
        //Sortimisloogikat pole.
    }
}
