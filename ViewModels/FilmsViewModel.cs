using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GodzillaRater.Data;
using GodzillaRater.Models;

namespace GodzillaRater.ViewModels;

public partial class FilmsViewModel : ViewModelBase
{
    private readonly List<Film> _allFilms;

    public ObservableCollection<Film> VisibleFilms { get; } = new();

    [ObservableProperty]
    private string _heading = "All films";

    public FilmsViewModel()
    {
        using var db = new AppDbContext();
        _allFilms = db.Films.ToList();

        ShowEra(null);
    }

    [RelayCommand]
    private void ShowEra(Era? era)
    {
        var films = _allFilms
            .Where(f => era == null || f.Era == era)
            .OrderBy(f => f.Year);

        VisibleFilms.Clear();
        foreach (var film in films)
        {
            VisibleFilms.Add(film);
        }

        Heading = era?.ToString() ?? "All films";
    }
    public void SetRating(Film film, double rating)
    {
        film.Rating = film.Rating == rating ? null : rating;

        using var db = new AppDbContext();
        db.Films.Update(film);
        db.SaveChanges();
    }
}