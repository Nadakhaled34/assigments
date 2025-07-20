using System;


//class Program
//{

//#region Q1
////Explain the difference between passing (Value type parameters) by value and by reference then write a suitable c# example.
////by value is The default  at which a copy of the variable is passed into the method and Any changes made to the parameter inside the method do not affect the original variable
////by reference allows the method to work directly with the original variable, and any changes inside the method will affect the original variable


//// Pass by value
//static void IncreaseByValue(int number)
//{
//    number += 10;
//    Console.WriteLine("Inside IncreaseByValue: " + number);
//}

//// Pass by reference
//static void IncreaseByReference(ref int number)
//{
//    number += 10;
//    Console.WriteLine("Inside IncreaseByReference: " + number);
//}

//static void Main()
//{
//    int a = 5;


//    IncreaseByValue(a);
//    Console.WriteLine("After IncreaseByValue: " + a);  // equal 5


//    IncreaseByReference(ref a);
//    Console.WriteLine("After IncreaseByReference: " + a);  // become 15

//    #endregion Q1

//#region Q2
////Explain the difference between passing (Reference type parameters) by value and by reference then write a suitable c# example.
//// Pass by Value You pass a copy of the reference and You can change what's inside the object and if you create a new object the original stays the same.
//// pass by reference You pass the actual reference You can change what's inside and also replace the entire object.

//#endregion Q2

#region Q3 
//Write a c# Function that accept 4 parameters from user and return result of summation and subtracting of two numbers
//class Program
//{

//    static (int sum, int difference) Calculate(int a, int b, int c, int d)
//    {
//        int sum = a + b;
//        int difference = a - b;
//        return (sum, difference);
//    }

//    static void Main(string[] args)
//    {

//        Console.Write("Enter first number: ");
//        int num1 = Convert.ToInt32(Console.ReadLine());

//        Console.Write("Enter second number: ");
//        int num2 = Convert.ToInt32(Console.ReadLine());

//        Console.Write("Enter third number: ");
//        int num3 = Convert.ToInt32(Console.ReadLine());

//        Console.Write("Enter fourth number: ");
//        int num4 = Convert.ToInt32(Console.ReadLine());


//        var result = Calculate(num1, num2, num3, num4);


//        Console.WriteLine("Summation of first two numbers: " + result.sum);
//        Console.WriteLine("Subtraction of first two numbers: " + result.difference);
//    }

//    #endregion Q3

//#region Q4
////Write a program in C# Sharp to create a function to calculate the sum of the individual digits of a given number.

//class Program
//{
//    static int SumOfDigits(int number)
//    {
//        int sum = 0;
//        while (number != 0)
//        {
//            sum += number % 10; 
//            number /= 10;      
//        }
//        return sum;
//    }

//    static void Main(string[] args)
//    {
//        Console.Write("Enter a number: ");
//        int num = Convert.ToInt32(Console.ReadLine());

//        int result = SumOfDigits(num);

//        Console.WriteLine("The sum of the digits of the number " + num + " is: " + result);
//    }
//}

//#endregion Q4

//#region Q5
////Create a function named "IsPrime", which receives an integer number and retuns true if it is prime, or false if it is not:
//class Program
//{ 
//    static bool IsPrime(int number)
//    {
//        if (number <= 1)
//            return false;

//        for (int i = 2; i <= Math.Sqrt(number); i++)
//        {
//            if (number % i == 0)
//                return false;
//        }

//        return true;
//    }

//    static void Main(string[] args)
//    {
//        Console.Write("Enter a number: ");
//        int num = Convert.ToInt32(Console.ReadLine());

//        if (IsPrime(num))
//            Console.WriteLine(num + " is a prime number.");
//        else
//            Console.WriteLine(num + " is not a prime number.");
//    }
//}

//#endregion Q5

//#region Q6
////Create a function named MinMaxArray, to return the minimum and maximum values stored in an array, using reference parameters
//class Program
//{

//    static void MinMaxArray(int[] numbers, ref int min, ref int max)
//    {
//        min = numbers[0];
//        max = numbers[0];

//        foreach (int num in numbers)
//        {
//            if (num < min)
//                min = num;

//            if (num > max)
//                max = num;
//        }
//    }

//    static void Main(string[] args)
//    {
//        int[] myArray = { 5, 3, 9, 1, 6, 8 };

//        int minValue = 0;
//        int maxValue = 0;

//        MinMaxArray(myArray, ref minValue, ref maxValue);

//        Console.WriteLine("Minimum value in the array: " + minValue);
//        Console.WriteLine("Maximum value in the array: " + maxValue);
//    }
//}


//#endregion Q6

//#region Q7
//// Create an iterative (non-recursive) function to calculate the factorial of the number specified as parameter
//class Program
//{

//    static long Factorial(int number)
//    {
//        long result = 1;

//        for (int i = 2; i <= number; i++)
//        {
//            result *= i;
//        }

//        return result;
//    }

//    static void Main(string[] args)
//    {
//        Console.Write("Enter a number: ");
//        int num = Convert.ToInt32(Console.ReadLine());

//        if (num < 0)
//        {
//            Console.WriteLine("Factorial not defined for negative numbers.");
//        }
//        else
//        {
//            long factorial = Factorial(num);
//            Console.WriteLine("Factorial of " + num + " is: " + factorial);
//        }
//    }
//}

//#endregion Q7

//#region Q8
////Create a function named "ChangeChar" to modify a letter in a certain position(0 based) of a string, replacing it with a different letter
//class Program
//{
    
//    static string ChangeChar(string input, int position, char newChar)
//    {
//        if (position < 0 || position >= input.Length)
//        {
//            Console.WriteLine("Error: Position is out of range.");
//            return input;
//        }

//        char[] charArray = input.ToCharArray(); 
//        charArray[position] = newChar;          
//        return new string(charArray);          
//    }

//    static void Main(string[] args)
//    {
//        Console.Write("Enter a string: ");
//        string original = Console.ReadLine();

//        Console.Write("Enter position to change (0-based): ");
//        int pos = Convert.ToInt32(Console.ReadLine());

//        Console.Write("Enter the new character: ");
//        char newChar = Convert.ToChar(Console.ReadLine());

//        string updated = ChangeChar(original, pos, newChar);
//        Console.WriteLine("Updated string: " + updated);
//    }
//}

//#endregion Q8



























