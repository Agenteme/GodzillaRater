using CommunityToolkit.Mvvm.ComponentModel;

namespace GodzillaRater.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase _currentPage;

    public MainWindowViewModel()
    {
        _currentPage = new WelcomeViewModel(ShowFilms);
    }

    private void ShowFilms() => CurrentPage = new FilmsViewModel();
}
