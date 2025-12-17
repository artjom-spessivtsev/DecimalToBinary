namespace DecimalToBinary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Decimal to binary");

            Console.WriteLine("Sisestas number:");
            int num = Convert.ToInt32(Console.ReadLine());

            //te peate kasutama while
            //kümnendarvud tuleb birnaararvudeks teisendada

            if (num == 0)
            {
                Console.WriteLine("Binary representation: 0");
                return;
            }
            string binaryNumber = "";
            while (num > 0)
            {
                binaryNumber = (num % 2) + binaryNumber;
                num /= 2;
            }
            Console.WriteLine("Binary representation: " + binaryNumber);
        }
    }
}