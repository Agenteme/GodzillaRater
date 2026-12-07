using System;
using CommunityToolkit.Mvvm.Input;

namespace GodzillaRater.ViewModels;

public partial class WelcomeViewModel : ViewModelBase
{
    private readonly Action _onStart;

    public WelcomeViewModel(Action onStart) => _onStart = onStart;

    [RelayCommand]
    private void Start() => _onStart();
}
