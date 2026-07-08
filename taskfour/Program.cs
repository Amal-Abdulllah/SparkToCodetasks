using System.Xml.Linq;

namespace taskfour
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ---------- TASK 1 - Personalized Welcome Function ----------
            Console.WriteLine("TASK 1 - Personalized Welcome Function");

            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            PrintWelcome(name);

            Console.WriteLine();


            // ---------- TASK 2 - Square Number Function ----------
            Console.WriteLine("TASK 2 - Square Number Function");

            Console.Write("Enter a number: ");
            int number = Convert.ToInt32(Console.ReadLine());

            int squareResult = Square(number);

            Console.WriteLine("The square is: " + squareResult);

            Console.WriteLine();


            // ---------- TASK 3 - Celsius to Fahrenheit Function ----------
            Console.WriteLine("TASK 3 - Celsius to Fahrenheit Function");

            Console.Write("Enter Celsius temperature: ");
            double celsius = Convert.ToDouble(Console.ReadLine());

            double fahrenheit = CelsiusToFahrenheit(celsius);

            Console.WriteLine("Fahrenheit: " + fahrenheit);

            Console.WriteLine();


            // ---------- TASK 4 - Fixed Menu Display Function ----------
            Console.WriteLine("TASK 4 - Fixed Menu Display Function");

            DisplayMenu();

            Console.WriteLine();


            // ---------- TASK 5 - Even or Odd Function ----------
            Console.WriteLine("TASK 5 - Even or Odd Function");

            Console.Write("Enter a number: ");
            int evenOddNumber = Convert.ToInt32(Console.ReadLine());

            bool isEvenResult = IsEven(evenOddNumber);

            if (isEvenResult == true)
            {
                Console.WriteLine("Even");
            }
            else
            {
                Console.WriteLine("Odd");
            }

            Console.WriteLine();


            // ---------- TASK 6 - Rectangle Area & Perimeter Functions ----------
            Console.WriteLine("TASK 6 - Rectangle Area & Perimeter Functions");

            Console.Write("Enter length: ");
            double length = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter width: ");
            double width = Convert.ToDouble(Console.ReadLine());

            double rectangleArea = CalculateArea(length, width);
            double rectanglePerimeter = CalculatePerimeter(length, width);

            Console.WriteLine("Area: " + rectangleArea);
            Console.WriteLine("Perimeter: " + rectanglePerimeter);

            Console.WriteLine();


            // ---------- TASK 7 - Grade Letter Function ----------
            Console.WriteLine("TASK 7 - Grade Letter Function");

            Console.Write("Enter score: ");
            int score = Convert.ToInt32(Console.ReadLine());

            string grade = GetGradeLetter(score);

            Console.WriteLine("Grade: " + grade);

            Console.WriteLine();


            // ---------- TASK 8 - Countdown Function ----------
            Console.WriteLine("TASK 8 - Countdown Function");

            Console.Write("Enter starting number: ");
            int startNumber = Convert.ToInt32(Console.ReadLine());

            Countdown(startNumber);

            Console.WriteLine();


            // ---------- TASK 9 - Overloaded Multiply Function ----------
            Console.WriteLine("TASK 9 - Overloaded Multiply Function");

            int multiplyResult1 = Multiply(3, 4);
            double multiplyResult2 = Multiply(2.5, 4.0);
            int multiplyResult3 = Multiply(2, 3, 4);

            Console.WriteLine("Multiply two int numbers: " + multiplyResult1);
            Console.WriteLine("Multiply two double numbers: " + multiplyResult2);
            Console.WriteLine("Multiply three int numbers: " + multiplyResult3);

            Console.WriteLine();


            // ---------- TASK 10 - Overloaded Area Calculator ----------
            Console.WriteLine("TASK 10 - Overloaded Area Calculator");

            Console.WriteLine("Choose shape:");
            Console.WriteLine("1. Square");
            Console.WriteLine("2. Rectangle");
            Console.Write("Enter choice: ");

            string shapeChoice = Console.ReadLine();

            if (shapeChoice == "1")
            {
                Console.Write("Enter side: ");
                double side = Convert.ToDouble(Console.ReadLine());

                double squareArea = CalculateArea(side);

                Console.WriteLine("Square area: " + squareArea);
            }
            else if (shapeChoice == "2")
            {
                Console.Write("Enter length: ");
                double rectangleLength = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter width: ");
                double rectangleWidth = Convert.ToDouble(Console.ReadLine());

                double area = CalculateArea(rectangleLength, rectangleWidth);

                Console.WriteLine("Rectangle area: " + area);
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }

            Console.WriteLine();


            // ---------- TASK 11 - Function-Based Calculator ----------
            Console.WriteLine("TASK 11 - Function-Based Calculator");

            bool calculatorRunning = true;

            while (calculatorRunning)
            {
                Console.WriteLine("Calculator Menu");
                Console.WriteLine("1. Add");
                Console.WriteLine("2. Subtract");
                Console.WriteLine("3. Multiply");
                Console.WriteLine("4. Divide");
                Console.WriteLine("5. Exit");
                Console.Write("Choose operation: ");

                string operationChoice = Console.ReadLine();

                if (operationChoice == "5")
                {
                    calculatorRunning = false;
                }
                else if (operationChoice == "1" || operationChoice == "2" || operationChoice == "3" || operationChoice == "4")
                {
                    Console.Write("Enter first number: ");
                    double num1 = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Enter second number: ");
                    double num2 = Convert.ToDouble(Console.ReadLine());

                    switch (operationChoice)
                    {
                        case "1":
                            DisplayResult("Addition", Add(num1, num2));
                            break;

                        case "2":
                            DisplayResult("Subtraction", Subtract(num1, num2));
                            break;

                        case "3":
                            DisplayResult("Multiplication", MultiplyNumbers(num1, num2));
                            break;

                        case "4":
                            DisplayResult("Division", DivideNumbers(num1, num2));
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                }

                Console.WriteLine();
            }


            // ---------- TASK 12 - Student Report Card Generator ----------
            Console.WriteLine("TASK 12 - Student Report Card Generator");

            Console.Write("Enter student name: ");
            string studentName = Console.ReadLine();

            Console.Write("Enter subject 1 score: ");
            double score1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter subject 2 score: ");
            double score2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter subject 3 score: ");
            double score3 = Convert.ToDouble(Console.ReadLine());

            double average = CalculateAverage(score1, score2, score3);
            string finalGrade = GetGradeLetter(average);

            PrintReportCard(studentName, average, finalGrade);
        }


        // ---------- TASK 1 FUNCTION ----------
        public static void PrintWelcome(string name)
        {
            Console.WriteLine("Welcome, " + name + "!");
            Console.WriteLine("We are happy to have you here.");
        }


        // ---------- TASK 2 FUNCTION ----------
        public static int Square(int number)
        {
            return number * number;
        }


        // ---------- TASK 3 FUNCTION ----------
        public static double CelsiusToFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }


        // ---------- TASK 4 FUNCTION ----------
        public static void DisplayMenu()
        {
            Console.WriteLine("1) Start");
            Console.WriteLine("2) Help");
            Console.WriteLine("3) Exit");
        }


        // ---------- TASK 5 FUNCTION ----------
        public static bool IsEven(int number)
        {
            return number % 2 == 0;
        }


        // ---------- TASK 6 FUNCTION ----------
        public static double CalculatePerimeter(double length, double width)
        {
            return 2 * (length + width);
        }


        // ---------- TASK 6 AND TASK 10 FUNCTION ----------
        public static double CalculateArea(double length, double width)
        {
            return length * width;
        }


        // ---------- TASK 7 FUNCTION ----------
        public static string GetGradeLetter(int score)
        {
            if (score >= 90)
            {
                return "A";
            }
            else if (score >= 80)
            {
                return "B";
            }
            else if (score >= 70)
            {
                return "C";
            }
            else if (score >= 60)
            {
                return "D";
            }
            else
            {
                return "F";
            }
        }


        // ---------- TASK 8 FUNCTION ----------
        public static void Countdown(int startNumber)
        {
            for (int i = startNumber; i >= 1; i--)
            {
                Console.WriteLine(i);
            }
        }


        // ---------- TASK 9 FUNCTIONS ----------
        public static int Multiply(int number1, int number2)
        {
            return number1 * number2;
        }

        public static double Multiply(double number1, double number2)
        {
            return number1 * number2;
        }

        public static int Multiply(int number1, int number2, int number3)
        {
            return number1 * number2 * number3;
        }


        // ---------- TASK 10 FUNCTION ----------
        public static double CalculateArea(double side)
        {
            return side * side;
        }


        // ---------- TASK 11 FUNCTIONS ----------
        public static double Add(double number1, double number2)
        {
            return number1 + number2;
        }

        public static double Subtract(double number1, double number2)
        {
            return number1 - number2;
        }

        public static double MultiplyNumbers(double number1, double number2)
        {
            return number1 * number2;
        }

        public static double DivideNumbers(double number1, double number2)
        {
            try
            {
                if (number2 == 0)
                {
                    throw new DivideByZeroException();
                }

                return number1 / number2;
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Cannot divide by zero.");
                return 0;
            }
        }

        public static void DisplayResult(string operationName, double result)
        {
            Console.WriteLine(operationName + " result: " + result);
        }


        // ---------- TASK 12 FUNCTIONS ----------
        public static double CalculateAverage(double score1, double score2, double score3)
        {
            return (score1 + score2 + score3) / 3;
        }

        public static string GetGradeLetter(double average)
        {
            if (average >= 90)
            {
                return "A";
            }
            else if (average >= 80)
            {
                return "B";
            }
            else if (average >= 70)
            {
                return "C";
            }
            else if (average >= 60)
            {
                return "D";
            }
            else
            {
                return "F";
            }
        }

        public static void PrintReportCard(string studentName, double average, string grade)
        {
            Console.WriteLine("========== REPORT CARD ==========");
            Console.WriteLine("Student Name: " + studentName);
            Console.WriteLine("Average: " + average);
            Console.WriteLine("Grade: " + grade);
            Console.WriteLine("=================================");
        }
    }
