using MovieAppTask.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace MovieAppTask.Models
{
    public class Movie : Media, IPlayable
    {
        public Genre Genre { get; set; }
        public bool Watched { get; set; }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}, Year: {Year}, Genre: {Genre}, Watched: {Watched}");
        }

        public void Play()
        {
            Console.WriteLine($"Playing {Title}...");
        }

        public void Stop()
        {
            Console.WriteLine($"{Title} stopped.");
        }

        public void MarkAsWatched()
        {
            Watched = true;
        }

        public void MarkAsUnwatched()
        {
            Watched = false;
        }
    }
}
z