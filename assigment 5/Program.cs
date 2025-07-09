class Program
{
    static void Main()
    {

        // #region Q19
        //Write a program that prints an identity matrix using for loop, in other words takes a value n from the user and shows the identity table of size n * n.

        //Console.Write("Enter the size of the identity matrix: ");
        //int n = int.Parse(Console.ReadLine());

        //for (int i = 0; i < n; i++)
        //{
        //    for (int j = 0; j < n; j++)
        //    {
        //        if (i == j)
        //            Console.Write("1 ");
        //        else
        //            Console.Write("0 ");
        //    }
        //    Console.WriteLine();
        //}
        // #endregion Q19

        //#region Q20
        ////Write a program in C# Sharp to find the sum of all elements of the array

        //Console.Write("Enter the number of elements in the array: ");
        //int n = int.Parse(Console.ReadLine());

        //int[] numbers = new int[n];
        //int sum = 0;

        //Console.WriteLine("Enter the elements of the array:");
        //for (int i = 0; i < n; i++)
        //{
        //    Console.Write($"Element {i + 1}: ");
        //    numbers[i] = int.Parse(Console.ReadLine());
        //    sum += numbers[i]; 
        //}

        //Console.WriteLine("The sum of all elements in the array is: " + sum);
        //#endregion Q20

        //#region Q21
        ////Write a program in C# Sharp to merge two arrays of the same size sorted in ascending order.

        //Console.Write("Enter the size of the arrays: ");
        //int size = int.Parse(Console.ReadLine());

        //int[] array1 = new int[size];
        //int[] array2 = new int[size];
        //int[] mergedArray = new int[size * 2];

        //Console.WriteLine("Enter elements of the first array:");
        //for (int i = 0; i < size; i++)
        //{
        //    Console.Write($"Element {i + 1}: ");
        //    array1[i] = int.Parse(Console.ReadLine());
        //}

        //Console.WriteLine("Enter elements of the second array:");
        //for (int i = 0; i < size; i++)
        //{
        //    Console.Write($"Element {i + 1}: ");
        //    array2[i] = int.Parse(Console.ReadLine());
        //}

        //for (int i = 0; i < size; i++)
        //{
        //    mergedArray[i] = array1[i];
        //    mergedArray[size + i] = array2[i];
        //}

        //Array.Sort(mergedArray);

        //Console.WriteLine("Merged and sorted array:");
        //foreach (int num in mergedArray)
        //{
        //    Console.Write(num + " ");
        //}
        //#endregion Q21

        //#region Q22
        ////Write a program in C# Sharp to count the frequency of each element of an array.

        //Console.Write("Enter the number of elements in the array: ");
        //int n = int.Parse(Console.ReadLine());

        //int[] arr = new int[n];
        //int[] freq = new int[n];

        //Console.WriteLine("Enter the elements of the array:");
        //for (int i = 0; i < n; i++)
        //{
        //    Console.Write($"Element {i + 1}: ");
        //    arr[i] = int.Parse(Console.ReadLine());
        //    freq[i] = -1; 
        //}

        //for (int i = 0; i < n; i++)
        //{
        //    int count = 1;
        //    if (freq[i] != -1)
        //        continue;

        //    for (int j = i + 1; j < n; j++)
        //    {
        //        if (arr[i] == arr[j])
        //        {
        //            count++;
        //            freq[j] = 0; 
        //        }
        //    }

        //    freq[i] = count;
        //}

        //Console.WriteLine("\nFrequency of each element:");
        //for (int i = 0; i < n; i++)
        //{
        //    if (freq[i] != 0)
        //    {
        //        Console.WriteLine($"{arr[i]} occurs {freq[i]} time(s)");
        //    }
        //}
        //#endregion Q22

        //#region Q23
        ////Write a program in C# Sharp to find maximum and minimum element in an array

        //Console.Write("Enter the number of elements in the array: ");
        //int n = int.Parse(Console.ReadLine());

        //int[] arr = new int[n];

        //Console.WriteLine("Enter the elements of the array:");
        //for (int i = 0; i < n; i++)
        //{
        //    Console.Write($"Element {i + 1}: ");
        //    arr[i] = int.Parse(Console.ReadLine());
        //}
        //int max = arr[0];
        //int min = arr[0];
        //for (int i = 1; i < n; i++)
        //{
        //    if (arr[i] > max)
        //        max = arr[i];

        //    if (arr[i] < min)
        //        min = arr[i];
        //}
        //Console.WriteLine($"\nMaximum element: {max}");
        //Console.WriteLine($"Minimum element: {min}");

        //#endregion Q23

        //#region Q24
        ////Write a program in C# Sharp to find the second largest element in an array
        //Console.Write("Enter the number of elements in the array: ");
        //int n = int.Parse(Console.ReadLine());

        //if (n < 2)
        //{
        //    Console.WriteLine("Array must have at least 2 elements.");
        //    return;
        //}

        //int[] arr = new int[n];

        //Console.WriteLine("Enter the elements of the array:");
        //for (int i = 0; i < n; i++)
        //{
        //    Console.Write($"Element {i + 1}: ");
        //    arr[i] = int.Parse(Console.ReadLine());
        //}

        //int first = int.MinValue;
        //int second = int.MinValue;

        //for (int i = 0; i < n; i++)
        //{
        //    if (arr[i] > first)
        //    {
        //        second = first;
        //        first = arr[i];
        //    }
        //    else if (arr[i] > second && arr[i] != first)
        //    {
        //        second = arr[i];
        //    }
        //}

        //if (second == int.MinValue)
        //{
        //    Console.WriteLine("There is no second largest element (all elements may be equal).");
        //}
        //else
        //{
        //    Console.WriteLine($"The second largest element is: {second}");
        //}
        //#endregion Q24

        //#region Q25
        //Consider an Array of Integer values with size N, having values as in this Example

        //Console.Write("Enter the size of the array: ");
        //int n = int.Parse(Console.ReadLine());

        //int[] arr = new int[n];

        //Console.WriteLine("Enter the elements:");
        //for (int i = 0; i < n; i++)
        //{
        //    Console.Write($"Element {i + 1}: ");
        //    arr[i] = int.Parse(Console.ReadLine());
        //}

        //Dictionary<int, int> firstIndex = new Dictionary<int, int>();
        //int maxDistance = 0;

        //for (int i = 0; i < n; i++)
        //{
        //    if (!firstIndex.ContainsKey(arr[i]))
        //    {
        //        firstIndex[arr[i]] = i;
        //    }
        //    else
        //    {

        //        int distance = i - firstIndex[arr[i]] - 1; 
        //        if (distance > maxDistance)
        //        {
        //            maxDistance = distance;
        //        }
        //    }
        //}

        //Console.WriteLine($"\nThe longest distance between two equal elements is: {maxDistance} cell(s)");
        //#endregion Q25

        //#region Q26
        ////Given a list of space separated words, reverse the order of the words.
        //string input = Console.ReadLine();
        //Console.WriteLine(string.Join(" ", input.Split(' ').Reverse()));
        //#endregion Q26

        //#region Q27
        ////Write a program to create two multidimensional arrays of same size. Accept value from user and store them in first array. Now copy all the elements of first array on second array and print second array.

        //Console.Write("Enter number of rows: ");
        //int rows = int.Parse(Console.ReadLine());

        //Console.Write("Enter number of columns: ");
        //int cols = int.Parse(Console.ReadLine());

        //int[,] firstArray = new int[rows, cols];
        //int[,] secondArray = new int[rows, cols];

        //Console.WriteLine("Enter elements of the first array:");
        //for (int i = 0; i < rows; i++)
        //{
        //    for (int j = 0; j < cols; j++)
        //    {
        //        Console.Write($"Element [{i},{j}]: ");
        //        firstArray[i, j] = int.Parse(Console.ReadLine());
        //    }
        //}

        //for (int i = 0; i < rows; i++)
        //{
        //    for (int j = 0; j < cols; j++)
        //    {
        //        secondArray[i, j] = firstArray[i, j];
        //    }
        //}

        //Console.WriteLine("\nSecond array (copied from first):");
        //for (int i = 0; i < rows; i++)
        //{
        //    for (int j = 0; j < cols; j++)
        //    {
        //        Console.Write(secondArray[i, j] + "\t");
        //    }
        //    Console.WriteLine();
        //}

        //#endregion Q27

        //#region Q28
        //// Write a Program to Print One Dimensional Array in Reverse Order
        //Console.Write("Enter the size of the array: ");
        //int n = int.Parse(Console.ReadLine());

        //int[] arr = new int[n];
        //Console.WriteLine("Enter array elements:");
        //for (int i = 0; i < n; i++)
        //{
        //    Console.Write($"Element {i + 1}: ");
        //    arr[i] = int.Parse(Console.ReadLine());
        //}

        //Console.WriteLine("\nArray in reverse order:");
        //for (int i = n - 1; i >= 0; i--)
        //{
        //    Console.Write(arr[i] + " ");
        //}

        //#endregion Q28
















    }
}