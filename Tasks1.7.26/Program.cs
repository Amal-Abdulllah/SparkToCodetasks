using System.Globalization;

namespace Tasks1._7._26
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // personal information card(task one)
            /*
            String name = "Amal Al Mujaini";
            int age = 23;
            double height = 1.65;
            bool isStudent = true;

            Console.WriteLine("Name: " + name);
            Console.WriteLine("Age: " + age);
            Console.WriteLine("Height: " + height + " m");
            Console.WriteLine("Is Student: " + isStudent);
            */


            //rectangle calculation(task two)
            /*
            Console.Write("enter length: ");
double length =  Convert .ToDouble(Console.ReadLine());

Console.WriteLine("enter width: ");
double width = Convert.ToDouble(Console.ReadLine());

double area = length * width;
double perimeter = 2 * (length + width);

Console.WriteLine("Area: " + area);
Console.WriteLine("Perimeter: " + perimeter);
            */


            // even or odd checker (task three)

            Console.Write("enter a whole number: ");
            int number = Convert.ToInt32(Console.ReadLine());

            if (number % 2 == 0)
            {
                Console.WriteLine(number + " the number is even.");

            }
            else
            {
                Console.WriteLine(number + " the number is  odd .");
            }
    }
}
