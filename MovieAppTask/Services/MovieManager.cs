using MovieAppTask.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace MovieAppTask.Services
{
    public class MovieManager
    {
        private readonly string _filePath = @"C:\Users\Elcin\Downloads\MovieAppTask\Data\movie.json";
        private List<Movie> _movies = new List<Movie>();
        public MovieManager()
        {
            LoadFromFile();
        }
        public void Add(Movie movie)
        {
            _movies.Add(movie);
            SaveToFile();
        }

        public void Show()
        {
            foreach (var movie in _movies)
            {
                movie.DisplayInfo();
            }
        }

        private void SaveToFile()
        {
            var json = JsonSerializer.Serialize(_movies, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }

        private void LoadFromFile()
        {
            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                _movies = JsonSerializer.Deserialize<List<Movie>>(json) ?? new List<Movie>();
            }
        }

        // Əlavə olaraq izlənilib/izlənilməyib statusunu dəyişmək üçün
        public void UpdateWatchStatus(string title, bool watched)
        {
            var movie = _movies.Find(m => m.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
            if (movie != null)
            {
                movie.Watched = watched;
                SaveToFile();
            }
            else
            {
                Console.WriteLine("Film tapılmadı!");
            }
        }
    }
}
