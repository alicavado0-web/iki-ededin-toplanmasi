namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("birinci ededi daxil edin");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("ikinci ededi daxil edin");
            int b = Convert.ToInt32(Console.ReadLine());
            int cem = Topla(a , b);
            Console.WriteLine("cem: " + cem); ;
        }
        static int Topla(int a , int b )
        {
            return a + b;
        }
        

    }
}
