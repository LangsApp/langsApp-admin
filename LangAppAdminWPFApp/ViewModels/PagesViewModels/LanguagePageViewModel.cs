using LangApp.Admin.WPF.DTOs.Requests;
using LangApp.Admin.WPF.Infrastructure;
using LangApp.Admin.WPF.Models;
using LangApp.Admin.WPF.Services;
using LangApp.Admin.WPF.Services.Interfaces;
using LangApp.Admin.WPF.ViewModels;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;

public class LanguagePageViewModel : INotifyPropertyChanged
{
    private readonly ILanguageService _languageService;
    private readonly IDialogService _dialogService;
    private CancellationTokenSource? _loadCancellationTokenSource;
    private const int PageSize = 5;
    private List<Language> _allLanguages = [];
    private List<Language> _copyAllLanguages = [];
    private PaginateViewModel<Language> _pagenateViewModel = new(0, 1, PageSize);
    private ICommand? _openAddLanguageCommand;
    private ICommand? _openEditLanguageCommand;
    private ICommand? _deleteLanguageCommand;
    private ICommand? _savePublicationChangesCommand;
    private string _searchText = string.Empty;

    public int CurrentPage => _pagenateViewModel.PaginateNumber;
    public event PropertyChangedEventHandler? PropertyChanged;
    public ObservableCollection<Language> Languages => _pagenateViewModel.PageCollection;
    public LanguagePageViewModel(ILanguageService languageService, IDialogService dialogService)
    {
        _pagenateViewModel.PageChanged += OnPageChanged;

        _languageService = languageService;
        _dialogService = dialogService;

        PreviousPageCommand = new RelayCommand(
            _ => _pagenateViewModel.ShowPage(CurrentPage - 1),
            _ => _pagenateViewModel.HasPreviousPage);

        NextPageCommand = new RelayCommand(
            _ => _pagenateViewModel.ShowPage(CurrentPage + 1),
            _ => _pagenateViewModel.HasNextPage);
    }

    public ICommand OpenAddLanguageCommand => _openAddLanguageCommand ??= new AsyncRelayCommand(OpenAddLanguageWindow);
    public ICommand OpenEditLanguageCommand => _openEditLanguageCommand
        ??= new RelayCommand(OpenEditLanguageWindow, CanOpenEditLanguageWindow);
    public ICommand DeleteLanguageCommand => _deleteLanguageCommand
        ??= new AsyncRelayCommand(DeleteLanguage, CanDeleteLanguage);
    public ICommand SavePublicationChangesCommand => _savePublicationChangesCommand
        ??= new AsyncRelayCommand(SavePublicationChanges);

    public string PageInfo
    {
        get
        {
            return _pagenateViewModel.PageInfo("languages");
        }
    }
    public ICommand PreviousPageCommand { get; }
    public ICommand NextPageCommand { get; }

    public async Task LoadLanguageAsync()
    {
        _loadCancellationTokenSource?.Cancel();
        _loadCancellationTokenSource?.Dispose();
        _loadCancellationTokenSource = new CancellationTokenSource();

        _allLanguages = await _languageService.GetLanguagesAsync(_loadCancellationTokenSource.Token);
        _copyAllLanguages = new List<Language>(_allLanguages.Select(l => new Language
        {
            Id = l.Id,
            Code = l.Code,
            Name = l.Name,
            Reviewed = l.Reviewed,
            Published = l.Published,
            CanChangeReviewed = l.CanChangeReviewed,
            CanChangePublished = l.CanChangePublished
        }));

        _allLanguages.Reverse();
        _copyAllLanguages.Reverse();

        foreach (var language in _allLanguages)
        {
            if (language.Published)
            {
                language.CanChangePublished = false;
            }
            if (language.Reviewed)
            {
                language.CanChangeReviewed = false;
            }
        }

        ApplyWordsFilter();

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

        var filteredLanguages = string.IsNullOrWhiteSpace(searchText)
            ? _allLanguages
            : _allLanguages
                .Where(language =>
                    language.Name.Contains(
                        searchText,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

        _pagenateViewModel.GetCollection(filteredLanguages);
        _pagenateViewModel.ShowPage(1);
    }

    private async Task SavePublicationChanges(object? param)
    {
        var updatedLanguages = new List<ReviewAndPublishDTO>();
        foreach (var language in _allLanguages)
        {
            if(language.Published && !language.Reviewed)
            {
                _dialogService.ShowError($"Language: {language.Name} " +
                    $"cannot be published without being reviewed.", "Error");
                continue;
            }

            if (language.Published != _copyAllLanguages.FirstOrDefault(cl => cl.Id == language.Id)?.Published
                || language.Reviewed != _copyAllLanguages.FirstOrDefault(cl => cl.Id == language.Id)?.Reviewed)
            {
                updatedLanguages.Add(
                    new ReviewAndPublishDTO
                    {
                        Id = language.Id,
                        Published = language.Published,
                        Reviewed = language.Reviewed
                    });
            }
        }
        _loadCancellationTokenSource = new CancellationTokenSource();

        await _languageService.PublishLanguagesAsync(updatedLanguages, _loadCancellationTokenSource.Token);
    }
    public async Task OpenAddLanguageWindow(object? _)
    {
        bool languageAdded = _dialogService.OpenAddLanguageDialog();

        if(!languageAdded)
        {
            return;
        }

        await LoadLanguageAsync();

        _dialogService.ShowInformation(
            "Language was added successfully.",
            "Success");
    }

    private void OnPageChanged(object? sender, EventArgs e)
    {
        NotifyPropertyChanged(nameof(CurrentPage));
        NotifyPropertyChanged(nameof(PageInfo));

        CommandManager.InvalidateRequerySuggested();
    }
    
    private bool CanOpenEditLanguageWindow(object? param)
    {
        return param is Language language && !language.Published;
    }
    private bool CanDeleteLanguage(object? param)
    {
        return param is Language language && !language.Published; 
    }

    private void OpenEditLanguageWindow(object? param)
    {
        if(param is not Language language)
        {
            return;
        }
        _dialogService.OpenEditLanguageDialog(language);
    }
    
    private async Task DeleteLanguage(object? param)
    {
        if(param is not Language language)
        {
            return;
        }

        var result = _dialogService.ConfirmAction("Are you sure to delete ", 
            language.Name, "Confirm deletion");
        if(result)
        {
            await _languageService.DeleteLanguageAsync(language.Id);
            _allLanguages.Remove(language);
            _pagenateViewModel.GetCollection(_allLanguages);
            _pagenateViewModel.ShowPage(CurrentPage);
        }
    }

    private void NotifyPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}