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

namespace TheMovies.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private const string ConnectionString = "Data Source=app.db";

        public event PropertyChangedEventHandler? PropertyChanged;
        public ObservableCollection<Movies> Moviess { get; } = new();
        public ObservableCollection<Generes> Generes { get; } = new();
        public ICommand LoadClickCommand { get;}
        public MainViewModel() 
        {
            LoadClickCommand = new AsyncRelayCommand(LoadClickAsync);
        }
        public async Task LoadClickAsync() 
        {
            IsLoading = true;
            Info = "Фильмы Загруженны";
           Moviess.Clear();
            await Task.Delay(2000);

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            var command = connection.CreateCommand();

            command.CommandText = "SELECT * FROM Movies";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                Id = reader.GetInt32(1);
                Name = reader.GetString(2);
                Rating = reader.GetDouble(3);
            }
            Info = $"Загружено товаров : {Moviess.Count}";
            _isLoading = false;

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
