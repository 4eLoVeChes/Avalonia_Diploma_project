using Avalonia.Controls;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using TheMovies.Model;
using TheMovies.ViewModel;

namespace TheMovies.MainViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private const string ConnectionString = "Data Source=app.db";

        public event PropertyChangedEventHandler? PropertyChanged;
        public ObservableCollection<Movies> Moviess { get; } = new();
        public ObservableCollection<Generes> Generes { get; } = new();
        public ICommand LoadClickCommand { get;}
        public ICommand AddClickCommand { get;}
        public MainViewModel() 
        {
            AddClickCommand = new AsyncRelayCommand(AddClickAsync);
            LoadClickCommand = new AsyncRelayCommand(LoadClickAsync);
        }
        public async Task LoadClickAsync()
        {
            IsLoading = true;
            Info = "Загрузка фильмов и жанров...";
            Moviess.Clear(); 

            await Task.Delay(2000);

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            
            command.CommandText = @"
        SELECT 
            Movies.Id, Movies.Name, Movies.Rating, 
            Generes.Name AS GenreName, Generes.Description AS GenreDescription
        FROM Movies m
        INNER JOIN Generes g ON m.Generes_Id = Generes.Id";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                
                var movie = new Movies
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Rating = reader.GetDouble(2),
                    
                    GenreName = reader.GetString(3),
                    GenreDescription = reader.GetString(4)
                };

                Moviess.Add(movie);
            }

            Info = $"Загружено фильмов: {Moviess.Count}";
            _isLoading = false;
        }
        public async Task AddClickAsync(string name, double rating, int generesId)
        {
            IsLoading = true;
            Info = "Добавление...";
            string connectionString = "Data Source=app.db";
            string sql = "INSERT INTO Movies (Name, Rating, Generes_id) VALUES (@Name, @Rating, @Generes_id)";

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            
                
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@Rating", rating);
                command.Parameters.AddWithValue("@Generes_id", generesId);

               
            
            Info = "Добавлено!";
            IsLoading = false;

        }
        private string _info = "Нажмите кнопку загрузки";
        public string Info
        {
            get => _info;
            set
            {
                _info = value;
                OnPropertyChanged();
            }
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
