using System.Collections.Generic;

namespace assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01 

            //Person[] people = new Person[3];

            //for(int i = 0; i < people?.Length; i++)
            //{
            //    Console.Write($"Enter Name of Person {i+1}: ");
            //    string Name = Console.ReadLine() ?? "None";

            //    Console.Write($"Enter Age of Person {i+1}: ");
            //    int Age = int.Parse(Console.ReadLine() ?? "0");

            //    people[i] = new Person(Name, Age);
            //}

            //Console.Clear();

            //Console.WriteLine("\nPeople Information:");
            //if(people == null || people.Length == 0)
            //{
            //    Console.WriteLine("No people information available.");
            //    return;
            //}
            //foreach (var person in people)
            //{
            //    Console.WriteLine(person);
            //}

            #endregion

            #region Q02

            //Console.WriteLine("Enter The Coordinates of Point 1:");
            //Console.Write("X: ");
            //int x1 = int.Parse(Console.ReadLine() ?? "0");
            //Console.Write("Y: ");
            //int y1 = int.Parse(Console.ReadLine() ?? "0");

            //Console.WriteLine("Enter The Coordinates of Point 2:");
            //Console.Write("X: ");
            //int x2 = int.Parse(Console.ReadLine() ?? "0");
            //Console.Write("Y: ");
            //int y2 = int.Parse(Console.ReadLine() ?? "0");

            //Point point1 = new Point(x1, y1);
            //Point point2 = new Point(x2, y2);

            //double distance = Point.Distance(point1, point2);



            //Console.WriteLine($"The distance between Point 1 and Point 2 is: {distance:f2}");


            #endregion

            #region Q03

            //Person[] people = new Person[3];

            //for (int i = 0; i < people?.Length; i++)
            //{
            //    Console.Write($"Enter Name of Person {i + 1}: ");
            //    string Name = Console.ReadLine() ?? "None";

            //    Console.Write($"Enter Age of Person {i + 1}: ");
            //    int Age = int.Parse(Console.ReadLine() ?? "0");

            //    people[i] = new Person(Name, Age);
            //}

            //Person oldestPerson = people is not null ? people[0] : new Person("None", 0);

            //for (int i = 1; i < people.Length; i++)
            //{
            //    if (people[i].Age > oldestPerson.Age)
            //    {
            //        oldestPerson = people[i];
            //    }
            //}
            //Console.Clear();

            //Console.WriteLine(oldestPerson);
            #endregion

            #region Q04

            //Console.WriteLine("Please Enter The Rectangle Data ");

            //Console.Write("Width: ");
            //double width = double.Parse(Console.ReadLine() ?? "0");

            //Console.Write("Height: ");
            //double height = double.Parse(Console.ReadLine() ?? "0");

            //Rectangle rectangle = new Rectangle();
            //rectangle.Width = width;
            //rectangle.Height = height;

            //Console.WriteLine(rectangle.DisplayInfo());

            #endregion
        }
    }
}
