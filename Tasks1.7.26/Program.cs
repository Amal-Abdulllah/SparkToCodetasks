using System.ComponentModel.Design;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Markup;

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
            /*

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
            */




            // voting eligibility (task four)
            /*
            Console.Write("enter your age");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.Write(" Do you have a valid ID card? (yes/no): ");
            string answer = Console.ReadLine();

            bool hasValidID = answer == ("yes");
                if (age >= 18 && hasValidID)
            {
                Console.WriteLine("You are eligible to vote.");
               
            }
            else
            {
                Console.WriteLine("You are not eligible to vote.");
            }
            */


            //grade letter lookup (task five)

            Console.Write("enter a grade letter (A, B, C, D ot F): ");
            char grade = Convert.ToChar(Console.ReadLine()); 
           
            switch (grade)
            {
                case 'A':
                    Console.WriteLine("Excellent");
                    break;

                case 'B':
                    Console.WriteLine("very good");
                    break;

                case 'C':
                    Console.WriteLine("good");
                    break;

                    case 'D':
                    Console.WriteLine("pass");
                    break;

                case 'F':
                    Console.WriteLine("fail");
                    break;

                default:
                    Console.WriteLine("invalid grade");
                    break;
            }

            // tempreature conversion (task six)

            Console.Write("enter a temperature in Celsius: ");
            double Celsius = Convert.ToDouble(Console.ReadLine());

            double Fahrenheit = (Celsius * 9 / 5) + 32;

            Console.WriteLine("Temperature in Fahrenheit: " + Fahrenheit);
             
            if (Celsius >10)
            {
                Console.WriteLine("weather classification: cold");
            }
            else if (Celsius >= 10 && Celsius <= 30)
            {
                Console.WriteLine("weather classification: mild");

            }

            else
            {
                Console.WriteLine("weather classification: hot");
            }


            // movie ticket pricing (task seven)

            Console.Write("enter your age");
            int age = Convert.ToInt32(Console.ReadLine());

            if (age >= 0 && age <= 12)
            {
                Console.WriteLine("category: child");
                Console.WriteLine("ticket price :2.00 OMR");

            }

            else if (age >= 13 && age <= 59) ;
            {
                Console.WriteLine(" category: adult");
                Console.WriteLine("ticket price: 5.00 OMR");

            }

            else if (age >= 60) ;
            {
                Console.WriteLine("category: senior");
                Console.WriteLine("ticket price: 3.00 OMR");
            }
            else
            {
                Console.WriteLine("invalid age");
            }


            // restutrant bill calculator (task eight)
             Console.Write("enter the total bill amount: ");
            double bill = Convert.ToDouble(Console.ReadLine());

            Console.Write("are you a loayal customer? (yes/no): ");
            string answer = Console.ReadLine();

            bool isLoyalCustomer = answer == "yes";
            
            double discount = 0;

            if (bill > 20 && isLoyalCustomer)
            {
                discount = bill 0.15;
            }
             
            double finalAmount = bill - discount;
             Console.WriteLine("Original bill amount:"  + bill + " OMR");
            Console.WriteLine("Discount amount: " + discount + " OMR");
            Console.WriteLine("Final bill amount: " + finalAmount + " OMR");


            // day name finder (task nine) 
            Console.WriteLine("enter a number from 1 to 7: ");
            int dayNumber = Convert.ToInt32(Console.ReadLine());

            switch (dayNumber) {

                case 1:
                    Console.WriteLine("sundat");
                    break;

                   case 2:
                    Console.WriteLine("monday");
                    break;

                    case 3:
                    Console.WriteLine("tuesday");
                    break;

                    case 4:
                    Console.WriteLine("wednesday");
                    break;

                    case 5:
                    Console.WriteLine("thursday");
                    break;

                case 6:
                console.WriteLine("friday");
                    break;

                case 7:
                    Console.WriteLine("saturday");
                    break;

                default:
                    Console.WriteLine("invalid day number");
                    break;




            }


            // mini calculator (task ten) 
            Console.Write("enter the first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());


            Console.Write("enter the second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            Console.Write('enter an operator (+, -, *, /): ");');
            char op = Convert.ToChar(Console.ReadLine());

            double result;

            switch (op) {


                case '+':
                    result = num1 + num2;
                    Console.WriteLine("result: " + result);
                    break;

                case '-':
                    result = num1 - num2;
                    Console.WriteLine("result: " + result);
                    break ;

                case '*':
                    result = num1 * num2;
                    Console.WriteLine("result: " + result);
                    break;

                case '/':
                    If(num2 != 0)
                    {
                        result = num1 / num2;
                        Console.WriteLine("result: " + result);
                    }
                    else
                    {
                        Console.WriteLine("error: division by zero");
                    }
                    break;

                case '%':
                    if (num2 != 0)
                    {
                        result = num1 % num2;
                        Console.WriteLine("result: " + result);
                    }
                    else
                    {
                        Console.WriteLine("error: cant be divided  by zero");
                    }
                    break;

                default:
                    Console.WriteLine("invalid operator");
                    break;


            }

            // loan eligitablity system (task eleven) 
             
            Console.Write("enter your age: "); 
            int age = Convert.ToInt32(Console.ReadLine());

            Console.Write("enter your monthly income: ");
            double.monthlyIncome = Convert.ToDouble(Console.ReadLine());

            Console.Write("do upi have an existing loan? (yes/no): ");
             string answer = Console.ReadLine();

            bool hasExistingLoan = answer == "yes";

            if (age >= 21 && age <= 60 && monthly income>= 400 && !hasExistingLoan )
            {
                Console.WriteLine("you are eligiable for a loan");

            }

            else
            {
                Console.WriteLine("you are not eligiable for a loan");

                if (age < 21 || age > 60)
                {
                    Console.WriteLine("Reason: Age is out of range.");
                }

                if (monthlyIncome < 400)
                {
                    Console.WriteLine("Reason: Monthly income is too low.");
                }

                if (hasExistingLoan)
                {
                    Console.WriteLine("Reason: Applicant has an existing loan.");
                }




            }


            // shipping cost calculator (task twelve)
            Console.Write("enter the weight of the package in kg: ");
            double wheight = Convert.ToDouble(Console.ReadLine());

            double baseCost = 0;
            double extraCost = 0;
            double totalShippingCost = 0;


            switch(regioncode)
            {
                case 'A':
                    baseCost = 1.000;

                    if (weight > 10)
                    {
                        extraCost = 5.000;

                    }

                    else if (weight > 5)
                    {
                        extraCost = 2.000;
                    }


                    else
                    {
                        extraCost = 0;
                    }

                    totalShippingCost = baseCost + extraCost;

                    Console.WriteLine(" Base Cost:" + baseCost + " OMR");
                    Console.WriteLine("Extra Cost: " + extraCost + " OMR");
                    Console.WriteLine("Total Shipping Cost: " + totalShippingCost + " OMR");
                    break;


                case "b":
                    baseCost = 3.000;
                     
                    if (weight > 10)
                    {
                        extraCost = 5.000;

                    }

                    else if (weight > 5) 
                    {
                        extraCost=2.000;

                    }
                    else
                    {
                        extraCharge = 0;
                    }

                    totalShippingCost += baseCost + extraCost;
                    Console.WriteLine("Base Cost: " + baseCost + " OMR");
                    Console.WriteLine("Extra Cost: " + extraCost + " OMR");
                    Console.WriteLine("Total Shipping Cost: " + totalShippingCost + " OMR");
                    break;

                default:
                    Console.WriteLine("invalid region code");
                    break; 





            }


            //triangle type checker (task thirteen)
        

            Console.Write("Enter first side: ");
            double side1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter second side: ");
            double side2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter third side: ");
            double side3 = Convert.ToDouble(Console.ReadLine());

            if (side1 + side2 > side3 && side1 + side3 > side2 && side2 + side3 > side1)
            {
                Console.WriteLine("The sides form a valid triangle.");

                if (side1 == side2 && side2 == side3)
                {
                    Console.WriteLine("Triangle type: Equilateral");
                }
                else if (side1 == side2 || side1 == side3 || side2 == side3)
                {
                    Console.WriteLine("Triangle type: Isosceles");
                }
                else
                {
                    Console.WriteLine("Triangle type: Scalene");
                }
            }
            else
            {
                Console.WriteLine("The sides do not form a valid triangle.");
            }

            //online store checkout(task fourteen)

            Console.Write("Enter product code (1 = Headphones, 2 = Keyboard, 3 = Mouse): ");
            int productCode = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter quantity: ");
            int quantity = Convert.ToInt32(Console.ReadLine());

            Console.Write("Do you have a discount coupon? (yes/no): ");
            string answer = Console.ReadLine();

            bool hasCoupon = answer == "yes";

            string productName = "";
            double unitPrice = 0;

            switch (productCode)
            {
                case 1:
                    productName = "Headphones";
                    unitPrice = 8.500;
                    break;

                case 2:
                    productName = "Keyboard";
                    unitPrice = 12.000;
                    break;

                case 3:
                    productName = "Mouse";
                    unitPrice = 5.000;
                    break;

                default:
                    Console.WriteLine("Invalid product code");
                    return;
            }

            double subtotal = unitPrice * quantity;
            double discount = 0;

            if (hasCoupon && subtotal > 20)
            {
                discount = subtotal * 0.10;
            }

            double amountAfterDiscount = subtotal - discount;
            double tax = amountAfterDiscount * 0.05;
            double finalTotal = amountAfterDiscount + tax;

            Console.WriteLine("Product: " + productName);
            Console.WriteLine("Subtotal: " + subtotal + " OMR");
            Console.WriteLine("Discount Amount: " + discount + " OMR");
            Console.WriteLine("Tax Amount: " + tax + " OMR");
            Console.WriteLine("Final Total: " + finalTotal + " OMR");


            // university admission desion (task fifteen) 


            Console.Write("Enter program type (S for Science, A for Arts): ");
            char programType = Convert.ToChar(Console.ReadLine());

            Console.Write("Enter GPA out of 4.0: ");
            double gpa = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter entrance exam score out of 100: ");
            double examScore = Convert.ToDouble(Console.ReadLine());

            Console.Write("Do you have an extracurricular achievement? (yes/no): ");
            string answer = Console.ReadLine();

            bool hasAchievement = answer == "yes";

            switch (programType)
            {
                case 'S':
                    Console.WriteLine("Program Type: Science");

                    if (gpa >= 3.0 && examScore >= 75)
                    {
                        Console.WriteLine("Final Result: Admitted");
                    }
                    else if (hasAchievement)
                    {
                        Console.WriteLine("Final Result: Conditionally Admitted");
                    }
                    else
                    {
                        Console.WriteLine("Final Result: Not Admitted");
                    }
                    break;

                case 'A':
                    Console.WriteLine("Program Type: Arts");

                    if (gpa >= 2.5 && examScore >= 60)
                    {
                        Console.WriteLine("Final Result: Admitted");
                    }
                    else if (hasAchievement)
                    {
                        Console.WriteLine("Final Result: Conditionally Admitted");
                    }
                    else
                    {
                        Console.WriteLine("Final Result: Not Admitted");
                    }
                    break;

                default:
                    Console.WriteLine("Invalid program type");
                    break;
            }



        }
    }

   



}
    



