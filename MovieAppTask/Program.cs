using MovieAppTask.Models;
using MovieAppTask.Services;
using System.Linq.Expressions;

namespace MovieAppTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MovieManager manager = new MovieManager();
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("Movie manager");
                Console.WriteLine("1. Add Movie");
                Console.WriteLine("2. Show All Movies");
                Console.WriteLine("3. Mark as Watched");
                Console.WriteLine("4. Mark as Unwatched");
                Console.WriteLine("5. Exit");

                Console.WriteLine("Your choice: ");
                var choice = Console.ReadLine();

                switch(choice)
                {
                    case "1":
                    Console.WriteLine("Title: ");
                    string title = Console.ReadLine();
                    Console.WriteLine("Year: ");
                    int year = int .Parse(Console.ReadLine());
                    Console.WriteLine("Genre (Action, Comedy, Drama, Horror, SciFi, Romance, Documentary): ");
                    Genre genre = Enum.Parse<Genre>(Console.ReadLine(), true);

                    var movie = new Movie { Title = title, Year = year, Genre = genre, Watched = false };
                    manager.Add(movie);
                        break;

                    case "2":
                    manager.Show();
                        break;
                    
                    case "3":
                    Console.WriteLine("Movie Name: ");
                    string t1 = Console.ReadLine();
                    manager.UpdateWatchStatus(t1, true);
                    break;

                    case "4":
                    Console.Write("Film adı: ");
                    string t2 = Console.ReadLine();
                    manager.UpdateWatchStatus(t2, false);
                    break;

                    case "5":
                        exit = true;
                        break;

                    default:
                    Console.WriteLine("Something is wrong!!!");
                        break;


                }
            }

        }
    }
}
