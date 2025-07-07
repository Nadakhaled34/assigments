using System;

class Program
{
    static void Main()
    {
        #region
        /// Write a program that allows the user to insert an integer then print all numbers between 1 to that number.
        //int number = int.Parse(Console.ReadLine());

        //for (int i = 1; i <= number; i++)
        //{
        //    Console.Write(i);
        //    if (i < number) ;
        //}
        #endregion

        #region
        ////Write a program that allows the user to insert an integer then print a multiplication table up to 12.

        //int number = int.Parse(Console.ReadLine());

        //for (int i = 1; i <= 12; i++)
        //{
        //    Console.Write(number * i + " ");
        //}

        #endregion

        #region
        /////Write a program that allows to user to insert number then print all even numbers between 1 to this number
        //int number = int.Parse(Console.ReadLine());

        //for (int i = 2; i <= number; i += 2)
        //{
        //    Console.Write(i + " ");
        //}
        #endregion

        #region
        /// Write a program that takes two integers then prints the power.
        //int a = int.Parse(Console.ReadLine());
        //int b = int.Parse(Console.ReadLine());

        //int result = 1;

        //for (int i = 0; i < b; i++)
        //{
        //    result *= a;
        //}
        //Console.WriteLine(result);
        #endregion
        #region
        //write a program to enter marks of five subjects and calculate total, average and percentage.

        //Console.WriteLine("Enter marks of five subjects:");

        //string[] input = Console.ReadLine().Split();
        //int total = 0;

        //for (int i = 0; i < 5; i++)
        //{
        //    int mark = int.Parse(input[i]);
        //    total += mark;
        //}

        //int average = total / 5;
        //int percentage = average; 

        //Console.WriteLine("Total marks = " + total);
        //Console.WriteLine("Average Marks = " + average);
        //Console.WriteLine("Percentage = " + percentage);

        #endregion

        #region
        // Write a program to input the month number and print the number of days in that month.
        //Console.Write("Month Number: ");
        //int month = int.Parse(Console.ReadLine());

        //int days;

        //if (month == 2)
        //{
        //    days = 28; // Ignoring leap years for simplicity
        //}
        //else if (month == 4 || month == 6 || month == 9 || month == 11)
        //{
        //    days = 30;
        //}
        //else if (month >= 1 && month <= 12)
        //{
        //    days = 31;
        //}
        //else
        //{
        ////    Console.WriteLine("Invalid month number!");
        //    return;
        //}
        //Console.WriteLine("Days in Month: " + days);
        #endregion

        #region
        //Write a program to create a Simple Calculator.
        //double a = double.Parse(Console.ReadLine());
        //char op = char.Parse(Console.ReadLine());
        //double b = double.Parse(Console.ReadLine());

        //switch (op)
        //{
        //    case '+':
        //        Console.WriteLine(a + b);
        //        break;
        //    case '-':
        //        Console.WriteLine(a - b);
        //        break;
        //    case '*':
        //        Console.WriteLine(a * b);
        //        break;
        //    case '/':
        //        if (b != 0)
        //            Console.WriteLine(a / b);
        //        else
        //            Console.WriteLine("Cannot divide by zero");
        //        break;
        //    default:
        //        Console.WriteLine("Invalid operator");
        //        break;
        //}
        #endregion

        #region
        //Write a program to allow the user to enter a string and print the REVERSE of it
        //Console.WriteLine("Enter an integer");
        //int num = int.Parse(Console.ReadLine());

        //int reverse = 0, remainder;


        //while (num != 0)
        //{
        //    remainder = num % 10;
        //    reverse = reverse * 10 + remainder;
        //    num /= 10;

        //}

        //Console.WriteLine($"Reversed: {reverse}");

        #endregion

        #region 
        ////Write a program in C# Sharp to find prime numbers within a range of numbers.
        
        //Console.WriteLine("Enter Starting number of range");
        //int start = int.Parse(Console.ReadLine());
        //Console.WriteLine("Enter Ending number of range");
        //int end = int.Parse(Console.ReadLine());

        //for (int i = start; i <= end; i++)
        //{
        //    int count = 0;
        //    for (int j = 1; j <= i; j++)
        //    {
        //        if (i % j == 0) count++;
        //        if (count > 2) break;
        //    }        

        //    if (count == 2)
        //        Console.Write($"{i} ");


        //}


        #endregion

        #region 
        ////Create a program that asks the user to input three points (x1, y1), (x2, y2), and (x3, y3), and determines whether these points lie on a single straight line.

        //Console.WriteLine("Enter the First Point");
        //int x1=int.Parse(Console.ReadLine());
        //int y1=int.Parse(Console.ReadLine());
        //Console.WriteLine("Enter the second Point");
        //int x2 = int.Parse(Console.ReadLine());
        //int y2 = int.Parse(Console.ReadLine());
        //Console.WriteLine("Enter the third Point");
        //int x3 = int.Parse(Console.ReadLine());
        //int y3 = int.Parse(Console.ReadLine());

        //double m1 = (y2 - y1) / (x2 - x1);
        //double m2 = (y3 - y1) / (x3 - x1);
        //if(m1==m2) 
        //    Console.WriteLine("They Lie on a single straight line");
        //else
        //    Console.WriteLine("They Don't lie on a single straight line");

        #endregion


        #region 
        //Within a company, the efficiency of workers is evaluated based on the duration required to complete a specific task

        //Console.WriteLine("Enter the time taken for the task");
        //double time = double.Parse(Console.ReadLine());

        //if (time >= 2 && time <= 3)
        //    Console.WriteLine("Highly Efficient");
        //else if (time > 3 && time <= 4)
        //    Console.WriteLine("Increase Your Speed");
        //else if (time > 4 && time <= 5)
        //    Console.WriteLine("Train to enhance your speed");
        //else if (time > 5)
        //    Console.WriteLine("Leave The Company");


        #endregion

    }
}