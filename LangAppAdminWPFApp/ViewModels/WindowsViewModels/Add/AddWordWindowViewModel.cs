using LangApp.Admin.WPF.DTOs.Requests;
using LangApp.Admin.WPF.Infrastructure;
using LangApp.Admin.WPF.Models;
using LangApp.Admin.WPF.Services.Interfaces;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace LangApp.Admin.WPF.ViewModels.WindowsViewModels.Add
{
    public class AddWordWindowViewModel : INotifyPropertyChanged
    {
        private readonly IWordsService _wordService;
        private readonly ICategoryService _categoryService;
        private ICommand? _closeAddWordWindowCommand;
        private ICommand? _saveWordsCommand;
        private ICommand? _addWordsToList;
        private bool _isFileLoaded;
        private string _loadedFileName = string.Empty;
        //private ICommand? _filterCommand;
        private ICommand? _loadWordsFromFileCommand;
        private CancellationTokenSource? _cancellationTokenSource;
        private ObservableCollection<string> newWordsToSave = new();
        private List<Category> _existingCategories = [];
        private string _category = string.Empty;
        private string newWordText = string.Empty;
        private CancellationTokenSource? _loadCancellationTokenSource;

        public event PropertyChangedEventHandler? PropertyChanged;
        public event EventHandler? CloseAddWordWindowRequested;
        public event EventHandler? WordsAddedSuccessfully;

        public AddWordWindowViewModel(IWordsService wordService, ICategoryService categoryService)
        {
            _wordService = wordService;
            _categoryService = categoryService;
        }

        public ICommand CloseAddWordWindowCommand =>
            _closeAddWordWindowCommand ??= new RelayCommand(CloseAddWordWindow);
        public ICommand AddWordsToListCommand => _addWordsToList ??= new RelayCommand(AddNewWordsToList);
        public ICommand SaveWordsCommand => _saveWordsCommand ??= new AsyncRelayCommand(AddNewWordsAsync);
        public ICommand LoadWordsFromFileCommand =>
            _loadWordsFromFileCommand ??= new AsyncRelayCommand(LoadWordsFromFile);

        //public ICommand FilterCommand => _filterCommand ??= new RelayCommand(FilterCategories);


        //public void FilterCategories(object? param)
        //{
        //    //MessageBox.Show("Test");
        //}

        public async Task LoadWordsFromFile(object? param)
        {
            _cancellationTokenSource = new CancellationTokenSource();
            var categories = new List<string>();

            var words = new List<string>();

            var dialog = new OpenFileDialog
            {
                Title = "Select a file with words",
                Filter = "JSON files (*.json)|*.json",
                Multiselect = false
            };

            if(dialog.ShowDialog() != true)
            {
                // доопрацювати повідомлення про помилку
                return;
            }


            var content = await File.ReadAllTextAsync(dialog.FileName);

            var dataset =
                JsonSerializer.Deserialize<Dictionary<string, List<string>>>(content);


            if (dataset == null)
            {
                // доопрацювати повідомлення про помилку
                return;
            }


            var request = new DataSetBaseWordsNCategoriesDTO
            {
                DataSet = dataset
            };

            await _wordService.ImportWordsWithCategoriesAsync(request, _cancellationTokenSource.Token);
            LoadedFileName = Path.GetFileName(dialog.FileName);
            IsFileLoaded = true;

            WordsAddedSuccessfully?.Invoke(this, EventArgs.Empty);
        }
        public void AddNewWordsToList(object? param)
        {
            if (!string.IsNullOrWhiteSpace(NewWordText))
            {
                newWordsToSave.Add(NewWordText);
                NewWordText = string.Empty;
                NotifyPropertyChanged(nameof(NewWordsToSave));
            }
        }

        public async Task AddNewWordsAsync(object? param)
        {
            _cancellationTokenSource = new CancellationTokenSource();

            if (!string.IsNullOrWhiteSpace(Category))
            {
                var request = new CreateBaseWordsByCategoryDTO
                {
                    CategoryName = Category,
                    Words = newWordsToSave.ToList()
                };

                await _wordService.AddNewBaseWordsByCategoryAsync(request, _cancellationTokenSource.Token);
            }
            else
            {
                var request = new CreateBaseWordDTO
                {
                    BaseWord = newWordsToSave.ToList()
                };

                await _wordService.AddNewBaseWordAsync(request, _cancellationTokenSource.Token);
            }

            WordsAddedSuccessfully?.Invoke(this, EventArgs.Empty);
        }

        public List<Category> ExistCategories
        {
            get => _existingCategories;

        }

        public string Category
        {
            get => _category;
            set
            {
                if (_category != value)
                {
                    _category = value;
                    NotifyPropertyChanged();
                }
            }
        }
        public string NewWordText
        {
            get => newWordText;
            set
            {
                if (newWordText != value)
                {
                    newWordText = value;
                    NotifyPropertyChanged();
                }
            }
        }

        public bool IsFileLoaded
        {
            get => _isFileLoaded;
            set
            {
                if (_isFileLoaded == value)
                {
                    return;
                }

                _isFileLoaded = value;
                NotifyPropertyChanged();
                NotifyPropertyChanged(nameof(IsManualEntryEnabled));
            }
        }

        public bool IsManualEntryEnabled => !IsFileLoaded;

        public string LoadedFileName
        {
            get => _loadedFileName;
            set
            {
                if (_loadedFileName == value)
                {
                    return;
                }

                _loadedFileName = value;
                NotifyPropertyChanged();
            }
        }

        public ObservableCollection<string> NewWordsToSave
        {
            get => newWordsToSave;
            set
            {
                if (newWordsToSave != value)
                {
                    newWordsToSave = value;
                    NotifyPropertyChanged();
                }
            }
        }

        public async Task LoadCategoriesAsync()
        {
            _loadCancellationTokenSource?.Cancel();
            _loadCancellationTokenSource?.Dispose();
            _loadCancellationTokenSource = new CancellationTokenSource();

            _existingCategories = await _categoryService.GetPublishedCategoriesAsync(_loadCancellationTokenSource.Token);
            NotifyPropertyChanged(nameof(ExistCategories));
        }


        public void CloseAddWordWindow(object? _)
        {
            CloseAddWordWindowRequested?.Invoke(this, EventArgs.Empty);
        }

        private void NotifyPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
