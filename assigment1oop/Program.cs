using System;
/////////////////////////////////////////////// PART 1 ////////////////////////////////
//#region  Q1
////Create an enum called "WeekDays"
//namespace EnumExample
//{
//    enum WeekDays
//    {
//        Saturday,
//        Sunday,
//        Monday,
//        Tuesday,
//        Wednesday,
//        Thursday,
//        Friday

//    }

//    class Program
//    {
//        static void Main(string[] args)
//        {
//            Console.WriteLine("Days of the week:");
//            foreach (WeekDays day in Enum.GetValues(typeof(WeekDays)))
//            {
//                Console.WriteLine(day);
//            }
//        }
//    }
//    #endregion Q1

//#region Q2
////Define a struct "Person" with properties "Name" and "Age"
//namespace StructExample
// {
//        struct Person
//        {
//            public string Name;
//            public int Age;

//            public Person(string name, int age)
//            {
//                Name = name;
//                Age = age;
//            }
//        }

//        class Program
//        {
//            static void Main(string[] args)
//            {
//                // Create and initialize an array of 3 Person structs
//                Person[] people = new Person[3];

//                people[0] = new Person("nada", 25);
//                people[1] = new Person("khaled", 30);
//                people[2] = new Person("mohamed", 22);

//                // Display details of all persons
//                Console.WriteLine("List of Persons:");
//                foreach (Person p in people)
//                {
//                    Console.WriteLine($"Name: {p.Name}, Age: {p.Age}");
//                }
//            }
//        }
//    }
//#endregion Q2

//#region Q3
////Create an enum called "Season" with the four seasons
//namespace SeasonExample
//{
//    enum Season
//    {
//        Spring,
//        Summer,
//        Autumn,
//        Winter
//    }

//    class Program
//    {
//        static void Main(string[] args)
//        {
//            Console.WriteLine("Enter a season (Spring, Summer, Autumn, Winter):");
//            string input = Console.ReadLine();

//            if (Enum.TryParse(typeof(Season), input, true, out object result))
//            {
//                Season season = (Season)result;

//                switch (season)
//                {
//                    case Season.Spring:
//                        Console.WriteLine("Spring: March to May");
//                        break;
//                    case Season.Summer:
//                        Console.WriteLine("Summer: June to August");
//                        break;
//                    case Season.Autumn:
//                        Console.WriteLine("Autumn: September to November");
//                        break;
//                    case Season.Winter:
//                        Console.WriteLine("Winter: December to February");
//                        break;
//                }
//            }
//            else
//            {
//                Console.WriteLine("Invalid season entered.");
//            }
//        }
//    }
//}
//#endregion Q3

//#region Q4
////Assign the following Permissions (Read, write, Delete, Execute) in a form of Enum.
//namespace PermissionExample
//{

//    [Flags]
//    enum Permissions
//    {
//        None = 0,
//        Read = 1,   
//        Write = 2,    
//        Delete = 4,    
//        Execute = 8     
//    }

//    class Program
//    {
//        static void Main(string[] args)
//        {

//            Permissions userPermissions = Permissions.Read | Permissions.Write;
//            Console.WriteLine("Initial Permissions: " + userPermissions);


//            userPermissions |= Permissions.Execute;
//            Console.WriteLine("After Adding Execute: " + userPermissions);


//            userPermissions &= ~Permissions.Write;
//            Console.WriteLine("After Removing Write: " + userPermissions);


//            bool hasDelete = (userPermissions & Permissions.Delete) == Permissions.Delete;
//            Console.WriteLine("Has Delete permission? " + hasDelete);


//            bool hasRead = userPermissions.HasFlag(Permissions.Read);
//            Console.WriteLine("Has Read permission? " + hasRead);
//        }
//    }
//}
//#endregion Q4

//#region Q5

//namespace ColorCheck
//{

//    enum Colors
//    {
//        Red,
//        Green,
//        Blue
//    }

//    class Program
//    {
//        static void Main(string[] args)
//        {
//            Console.WriteLine("Enter a color name:");
//            string input = Console.ReadLine();

//            if (Enum.TryParse(typeof(Colors), input, true, out object result))
//            {
//                Colors color = (Colors)result;
//                Console.WriteLine($"{color} is a primary color.");
//            }
//            else
//            {
//                Console.WriteLine($"{input} is not a primary color.");
//            }
//        }
//    }
//}

//#endregion Q5

//#region Q6
////Create a struct called "Point" 
//namespace PointDistance
//{
//    struct Point
//    {
//        public double X;
//        public double Y;

//        public Point(double x, double y)
//        {
//            X = x;
//            Y = y;
//        }
//    }

//    class Program
//    {
//        static void Main(string[] args)
//        {

//            Console.WriteLine("Enter X for Point 1:");
//            double x1 = double.Parse(Console.ReadLine());

//            Console.WriteLine("Enter Y for Point 1:");
//            double y1 = double.Parse(Console.ReadLine());



//            Console.WriteLine("Enter X for Point 2:");
//            double x2 = double.Parse(Console.ReadLine());

//            Console.WriteLine("Enter Y for Point 2:");
//            double y2 = double.Parse(Console.ReadLine());



//            Point p1 = new Point(x1, y1);
//            Point p2 = new Point(x2, y2);


//            double distance = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
//            Console.WriteLine($"Distance between points: {distance:F2}");
//        }
//    }
//}
//#endregion Q6

//#region Q7
////Create a struct called "Person" 
//namespace OldestPersonFinder
//{
//    struct Person
//    {
//        public string Name;
//        public int Age;

//        public Person(string name, int age)
//        {
//            Name = name;
//            Age = age;
//        }
//    }

//    class Program
//    {
//        static void Main(string[] args)
//        {
//            Person[] people = new Person[3];


//            for (int i = 0; i < people.Length; i++)
//            {
//                Console.WriteLine($"Enter name of person {i + 1}:");
//                string name = Console.ReadLine();

//                Console.WriteLine($"Enter age of person {i + 1}:");
//                int age = int.Parse(Console.ReadLine());

//                people[i] = new Person(name, age);
//            }


//            Person oldest = people[0];
//            for (int i = 1; i < people.Length; i++)
//            {
//                if (people[i].Age > oldest.Age)
//                {
//                    oldest = people[i];
//                }
//            }


//            Console.WriteLine($"\nThe oldest person is {oldest.Name}, Age: {oldest.Age}");
//        }
//    }
//}
//#endregion Q7

/////////////////////////////////////////////// PART 2 ////////////////////////////////



