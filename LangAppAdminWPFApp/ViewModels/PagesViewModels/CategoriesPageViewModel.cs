using LangApp.Admin.WPF.DTOs.Requests;
using LangApp.Admin.WPF.Infrastructure;
using LangApp.Admin.WPF.Models;
using LangApp.Admin.WPF.Services;
using LangApp.Admin.WPF.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace LangApp.Admin.WPF.ViewModels.PagesViewModels
{
    public class CategoriesPageViewModel : INotifyPropertyChanged
    {
        private readonly ICategoryService _categoryService;
        private readonly IDialogService _dialogService;
        private CancellationTokenSource? _loadCancellationTokenSource;
        private const int PageSize = 5;
        private List<Category> _allCategories = [];
        private List<Category> _copyAllCategories = [];
        private PaginateViewModel<Category> _pagenateViewModel = new(0, 1, PageSize);
        private ICommand? _openAddCategoryCommand;
        private ICommand? _openEditCategoryCommand;
        private ICommand? _deleteCategoryCommand;
        private ICommand? _savePublicationChangesCommand;
        private string _searchText = string.Empty;

        public int CurrentPage => _pagenateViewModel.PaginateNumber;
        public event PropertyChangedEventHandler? PropertyChanged;
        public ObservableCollection<Category> Categories => _pagenateViewModel.PageCollection;


        public CategoriesPageViewModel(
            ICategoryService categoryService, 
            IDialogService dialogService)
        {
            _pagenateViewModel.PageChanged += OnPageChanged;

            _categoryService = categoryService;
            _dialogService = dialogService;

            PreviousPageCommand = new RelayCommand(
            _ => _pagenateViewModel.ShowPage(CurrentPage - 1),
            _ => _pagenateViewModel.HasPreviousPage);

            NextPageCommand = new RelayCommand(
                _ => _pagenateViewModel.ShowPage(CurrentPage + 1),
                _ => _pagenateViewModel.HasNextPage);
        }

        public ICommand OpenAddCategoryCommand => _openAddCategoryCommand ??= new AsyncRelayCommand(OpenAddCategoryWindow);
        public ICommand OpenEditCategoryCommand => _openEditCategoryCommand 
            ??= new RelayCommand(OpenEditCategoryWindow, CanOpenEditCategoryWindow);
        public ICommand DeleteCategoryCommand => _deleteCategoryCommand 
            ??= new AsyncRelayCommand(DeleteCategory, CanDeleteCategory);
        public ICommand SavePublicationChangesCommand => _savePublicationChangesCommand
            ??= new AsyncRelayCommand(SavePublicationChanges);

        public string PageInfo
        {
            get
            {
                return _pagenateViewModel.PageInfo("categories");
            }
        }

        
        public ICommand PreviousPageCommand { get; }
        public ICommand NextPageCommand { get; }
        

        public async Task LoadCategoriesAsync()
        {
            _loadCancellationTokenSource?.Cancel();
            _loadCancellationTokenSource?.Dispose();
            _loadCancellationTokenSource = new CancellationTokenSource();

            _allCategories = await _categoryService.GetCategoriesAsync(_loadCancellationTokenSource.Token);
            
            _copyAllCategories = new List<Category>(_allCategories.Select(c => new Category
            {
                Id = c.Id,
                Name = c.Name,
                Published = c.Published,
                Reviewed = c.Reviewed,
                CanChangePublished = c.CanChangePublished,
                CanChangeReviewed = c.CanChangeReviewed
            }));

            _allCategories.Reverse();
            _copyAllCategories.Reverse();

            foreach (var category in _allCategories)
            {
                if(category.Published)
                {
                    category.CanChangePublished = false;
                }
                if(category.Reviewed)
                {
                    category.CanChangeReviewed = false;
                }
            }
            _pagenateViewModel.GetCollection(_allCategories);
            _pagenateViewModel.ShowPage(1);

            //ShowPage(1);
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText == value)
                {
                    return;
                }

                _searchText = value;
                NotifyPropertyChanged();

                ApplyWordsFilter();
            }
        }

        private void ApplyWordsFilter()
        {
            var searchText = _searchText.Trim();

            var filteredWords = string.IsNullOrWhiteSpace(searchText)
                ? _allCategories
                : _allCategories
                    .Where(category =>
                        category.Name.Contains(
                            searchText,
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();

            _pagenateViewModel.GetCollection(filteredWords);
            _pagenateViewModel.ShowPage(1);
        }
        private async Task SavePublicationChanges(object? param)
        {
            //var updatedCategories = _allCategories.Where(c => c.Published != _copyAllCategories.FirstOrDefault(cc => cc.Id == c.Id)?.Published
            //    || c.Reviewed != _copyAllCategories.FirstOrDefault(cc => cc.Id == c.Id)?.Reviewed).ToList();

            var updatedCategories = new List<ReviewAndPublishDTO>();
            foreach (var category in _allCategories)
            {
                if(category.Published && !category.Reviewed)
                {
                    _dialogService.ShowError($"Category: {category.Name} cannot be published without being reviewed.", "Error");
                    continue;
                }

                if(category.Published != _copyAllCategories.FirstOrDefault(cc => cc.Id == category.Id)?.Published
                    || category.Reviewed != _copyAllCategories.FirstOrDefault(cc => cc.Id == category.Id)?.Reviewed)
                {
                    updatedCategories.Add(
                        new ReviewAndPublishDTO
                        {
                            Id = category.Id,
                            Published = category.Published,
                            Reviewed = category.Reviewed
                        });
                }
            }

            _loadCancellationTokenSource = new CancellationTokenSource();

            await _categoryService.PublishCategoriesAsync(updatedCategories, _loadCancellationTokenSource.Token);
        }
        private bool CanOpenEditCategoryWindow(object? param)
        {
            return param is Category category && !category.Published;
        }
        private bool CanDeleteCategory(object? param)
        {
            return param is Category category && !category.Published;
        }

        private async Task OpenAddCategoryWindow(object? _)
        {
            bool categoryAdded = _dialogService.OpenAddCategoryDialog();

            if(!categoryAdded)
            {
                return;
            }

            await LoadCategoriesAsync();

            _dialogService.ShowInformation(
                    "Category was added successfully.",
                    "Success");
        }

        private void OpenEditCategoryWindow(object? param)
        {
            if (param is not Category category)
            {
                return;
            }
            _dialogService.OpenEditCategoryDialog(category);
        }

        private async Task DeleteCategory(object? param)
        {
            if (param is not Category category)
            {
                return;
            }
            var result = _dialogService.ConfirmAction("Are you sure to delete ", 
                category.Name, "Confirm deletion");

            if(result)
            {
                await _categoryService.DeleteCategoryAsync(category.Id);
                _allCategories.Remove(category);
                _pagenateViewModel.GetCollection(_allCategories);
                _pagenateViewModel.ShowPage(CurrentPage);
            }
        }

        private void OnPageChanged(object? sender, EventArgs e)
        {
            NotifyPropertyChanged(nameof(CurrentPage));
            NotifyPropertyChanged(nameof(PageInfo));

            CommandManager.InvalidateRequerySuggested();
        }

        private void NotifyPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
