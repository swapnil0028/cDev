// Console.WriteLine("Hello, World!");

using System;
namespace MyFirstProjec
{
    class Program
    {
        static void stringToInt (string[] args)
        {

            string textInt = "-20";
            int age = Convert.ToInt32(textInt);
            Console.WriteLine(age);
           
            string textBigNumber = "199930029992";
            long bigNumber = Convert.ToInt64(textBigNumber);
            Console.WriteLine(bigNumber);


            string textDouble =  "-55.23";
            double negative = Convert.ToDouble(textDouble);
            Console.WriteLine(negative);


            string textFloat = "52.00006001";
            float precesion = Convert.ToSingle(textFloat);
            Console.WriteLine(precesion);


            string textDecimal = "120.999292";
            decimal money = Convert.ToDecimal(textDecimal);
            Console.WriteLine(money);



           Console.ReadLine();
        }
    }
}