using System;
using Avalonia.Controls;
using Avalonia.Input;
using GodzillaRater.Models;
using GodzillaRater.ViewModels;

namespace GodzillaRater.Views;

public partial class FilmsView : UserControl
{
    public FilmsView()
    {
        InitializeComponent();
    }

    private void OnStarsPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is not Control { DataContext: Film film } stars)
        {
            return;
        }

        if (DataContext is not FilmsViewModel viewModel)
        {
            return;
        }

        var x = e.GetPosition(stars).X;
        var rating = Math.Ceiling(x / stars.Bounds.Width * 10) / 2;
        rating = Math.Clamp(rating, 0.5, 5);

        viewModel.SetRating(film, rating);
    }
}