namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Test std1 = new Test(78, 72);
            Test std2 = new Test(78, 72);

            std1.setMid(88);
            std1.setFinal(82);

            Console.WriteLine("1: " + std1.Getavg().ToString());

            int mid = std2.GetMid();
            int final = std2.GetFinal();

            Console.WriteLine(((mid + final) / 2.0).ToString());
        }
    }
}
