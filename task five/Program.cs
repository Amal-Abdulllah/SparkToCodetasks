namespace task_five
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                // ---------- TASK 1 - Fixed Grades Array ----------
                {
                    Console.WriteLine("TASK 1 - Fixed Grades Array");

                    int[] grades = new int[5];

                    for (int i = 0; i < grades.Length; i++)
                    {
                        Console.Write("Enter grade " + (i + 1) + ": ");
                        grades[i] = Convert.ToInt32(Console.ReadLine());
                    }

                    Console.WriteLine("The grades are:");

                    foreach (int grade in grades)
                    {
                        Console.WriteLine(grade);
                    }

                    Console.WriteLine();
                }


                // ---------- TASK 2 - Dynamic To-Do List ----------
                {
                    Console.WriteLine("TASK 2 - Dynamic To-Do List");

                    List<string> todoList = new List<string>();

                    for (int i = 0; i < 5; i++)
                    {
                        Console.Write("Enter task " + (i + 1) + ": ");
                        string task = Console.ReadLine();

                        todoList.Add(task);
                    }

                    Console.WriteLine("Your to-do list:");

                    int taskNumber = 1;

                    foreach (string task in todoList)
                    {
                        Console.WriteLine(taskNumber + ". " + task);
                        taskNumber++;
                    }

                    Console.WriteLine();
                }


                // ---------- TASK 3 - Browsing History Stack ----------
                {
                    Console.WriteLine("TASK 3 - Browsing History Stack");

                    Stack<string> pageHistory = new Stack<string>();

                    for (int i = 0; i < 3; i++)
                    {
                        Console.Write("Enter website URL " + (i + 1) + ": ");
                        string url = Console.ReadLine();

                        pageHistory.Push(url);
                    }

                    string currentPage = pageHistory.Pop();

                    Console.WriteLine("You pressed back from: " + currentPage);
                    Console.WriteLine("You landed on: " + pageHistory.Peek());

                    Console.WriteLine();
                }


                // ---------- TASK 4 - Customer Service Queue ----------
                {
                    Console.WriteLine("TASK 4 - Customer Service Queue");

                    Queue<string> customers = new Queue<string>();

                    for (int i = 0; i < 3; i++)
                    {
                        Console.Write("Enter customer name " + (i + 1) + ": ");
                        string customerName = Console.ReadLine();

                        customers.Enqueue(customerName);
                    }

                    string servedCustomer = customers.Dequeue();

                    Console.WriteLine("Served customer: " + servedCustomer);

                    Console.WriteLine();
                }


                // ---------- TASK 5 - Array Grade Range ----------
                {
                    Console.WriteLine("TASK 5 - Array Grade Range");

                    int[] grades = new int[5];

                    for (int i = 0; i < grades.Length; i++)
                    {
                        Console.Write("Enter grade " + (i + 1) + ": ");
                        grades[i] = Convert.ToInt32(Console.ReadLine());
                    }

                    Array.Sort(grades);

                    int total = 0;

                    foreach (int grade in grades)
                    {
                        total = total + grade;
                    }

                    double average = total / 5.0;

                    Console.WriteLine("Lowest grade: " + grades[0]);
                    Console.WriteLine("Highest grade: " + grades[grades.Length - 1]);
                    Console.WriteLine("Average grade: " + average);

                    Console.WriteLine();
                }


                // ---------- TASK 6 - Filtered Shopping List ----------
                {
                    Console.WriteLine("TASK 6 - Filtered Shopping List");

                    List<string> shoppingList = new List<string>();

                    bool addingItems = true;

                    while (addingItems)
                    {
                        Console.Write("Enter shopping item or type done: ");
                        string item = Console.ReadLine();

                        if (item == "done")
                        {
                            addingItems = false;
                        }
                        else
                        {
                            shoppingList.Add(item);
                        }
                    }

                    Console.WriteLine("Shopping list before removal:");

                    foreach (string item in shoppingList)
                    {
                        Console.WriteLine("- " + item);
                    }

                    Console.Write("Enter item to remove: ");
                    string itemToRemove = Console.ReadLine();

                    bool removed = shoppingList.Remove(itemToRemove);

                    if (removed == true)
                    {
                        Console.WriteLine("Item removed.");
                    }
                    else
                    {
                        Console.WriteLine("Item not found.");
                    }

                    Console.WriteLine("Shopping list after removal:");

                    foreach (string item in shoppingList)
                    {
                        Console.WriteLine("- " + item);
                    }

                    Console.WriteLine();
                }


                // ---------- TASK 7 - High Score Podium ----------
                {
                    Console.WriteLine("TASK 7 - High Score Podium");

                    List<int> scores = new List<int>();

                    for (int i = 0; i < 5; i++)
                    {
                        Console.Write("Enter game score " + (i + 1) + ": ");
                        int score = Convert.ToInt32(Console.ReadLine());

                        scores.Add(score);
                    }

                    scores.Sort();
                    scores.Reverse();

                    Console.WriteLine("High Score Podium:");
                    Console.WriteLine("1st place: " + scores[0]);
                    Console.WriteLine("2nd place: " + scores[1]);
                    Console.WriteLine("3rd place: " + scores[2]);

                    Console.WriteLine();
                }


                // ---------- TASK 8 - Undo Last Action ----------
                {
                    Console.WriteLine("TASK 8 - Undo Last Action");

                    Stack<string> editorActions = new Stack<string>();

                    bool addingActions = true;

                    while (addingActions)
                    {
                        Console.Write("Enter an action or type stop: ");
                        string action = Console.ReadLine();

                        if (action == "stop")
                        {
                            addingActions = false;
                        }
                        else
                        {
                            editorActions.Push(action);
                        }
                    }

                    Console.WriteLine("Undo actions:");

                    if (editorActions.Count > 0)
                    {
                        string undoneAction1 = editorActions.Pop();
                        Console.WriteLine("Undo 1: " + undoneAction1);
                    }

                    if (editorActions.Count > 0)
                    {
                        string undoneAction2 = editorActions.Pop();
                        Console.WriteLine("Undo 2: " + undoneAction2);
                    }

                    Console.WriteLine("Actions left in the stack:");

                    foreach (string action in editorActions)
                    {
                        Console.WriteLine("- " + action);
                    }

                    Console.WriteLine();
                }


                // ---------- TASK 9 - Grade Analyzer with Functions ----------
                {
                    Console.WriteLine("TASK 9 - Grade Analyzer with Functions");

                    List<int> analyzerGrades = new List<int>();

                    Console.Write("How many grades do you want to enter? ");
                    int gradeCount = Convert.ToInt32(Console.ReadLine());

                    for (int i = 0; i < gradeCount; i++)
                    {
                        Console.Write("Enter grade " + (i + 1) + ": ");
                        int grade = Convert.ToInt32(Console.ReadLine());

                        analyzerGrades.Add(grade);
                    }

                    double average = CalculateAverage(analyzerGrades);
                    int firstFailing = FindFirstFailing(analyzerGrades);

                    Console.WriteLine("Average grade: " + average);

                    if (firstFailing < 60 && analyzerGrades.Contains(firstFailing))
                    {
                        Console.WriteLine("First failing grade: " + firstFailing);
                    }
                    else
                    {
                        Console.WriteLine("No failing grade found.");
                    }

                    Console.WriteLine();
                }


                // ---------- TASK 10 - Print Queue Manager ----------
                {
                    Console.WriteLine("TASK 10 - Print Queue Manager");

                    Queue<string> printQueue = new Queue<string>();

                    bool addingJobs = true;

                    while (addingJobs)
                    {
                        Console.Write("Enter print job name or type done: ");
                        string jobName = Console.ReadLine();

                        if (jobName == "done")
                        {
                            addingJobs = false;
                        }
                        else
                        {
                            printQueue.Enqueue(jobName);
                        }
                    }

                    Console.WriteLine("Print queue before cancellation:");

                    foreach (string job in printQueue)
                    {
                        Console.WriteLine("- " + job);
                    }

                    Console.Write("Enter the job name to cancel: ");
                    string jobToCancel = Console.ReadLine();

                    printQueue = RemoveJob(printQueue, jobToCancel);

                    Console.WriteLine("Print queue after cancellation:");

                    foreach (string job in printQueue)
                    {
                        Console.WriteLine("- " + job);
                    }

                    Console.WriteLine();
                }
            }


        // ---------- TASK 9 FUNCTION ----------
        public static double CalculateAverage(List<int> grades)
        {
            if (grades.Count == 0)
            {
                return 0;
            }

            int total = 0;

            foreach (int grade in grades)
            {
                total = total + grade;
            }

            double average = total / Convert.ToDouble(grades.Count);

            return average;
        }


        // ---------- TASK 9 FUNCTION ----------
        public static int FindFirstFailing(List<int> grades)
        {
            int firstFailing = grades.Find(x => x < 60);

            return firstFailing;
        }


        // ---------- TASK 10 FUNCTION ----------
        public static Queue<string> RemoveJob(Queue<string> printQueue, string jobNameToRemove)
        {
            Queue<string> updatedQueue = new Queue<string>();

            while (printQueue.Count > 0)
            {
                string currentJob = printQueue.Dequeue();

                if (currentJob != jobNameToRemove)
                {
                    updatedQueue.Enqueue(currentJob);
                }
            }

            return updatedQueue;
        }
    }
}
