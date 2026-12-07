using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GodzillaRater.Models;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;

namespace GodzillaRater.ViewModels;

public partial class FilmsViewModel : ViewModelBase
{
    private readonly List<Film> _allFilms = new()
    {
        new Film("Godzilla", 1954, Era.Showa, "The original that started it all."),
        new Film("King Kong vs. Godzilla", 1962, Era.Showa, "Two icons clash."),
        new Film("Mothra vs. Godzilla", 1964, Era.Showa, "Godzilla faces the giant moth."),
        new Film("The Return of Godzilla", 1984, Era.Heisei, "A darker reboot of the series."),
        new Film("Godzilla vs. Biollante", 1989, Era.Heisei, "Godzilla meets a plant-based monster."),
        new Film("Godzilla 2000", 1999, Era.Millennium, "The start of the Millennium series."),
        new Film("Shin Godzilla", 2016, Era.Reiwa, "A bureaucratic nightmare meets a monster."),
        new Film("Godzilla Minus One", 2023, Era.Reiwa, "Post-war Japan faces Godzilla."),
        new Film("Godzilla", 1998, Era.TriStar, "The American take from TriStar."),
        new Film("Godzilla", 2014, Era.MonsterVerse, "The first MonsterVerse film."),
        new Film("Godzilla: King of the Monsters", 2019, Era.MonsterVerse, "Titans awaken.")
    };
    public ObservableCollection<Film> VisibleFilms { get; } = new();

    [ObservableProperty]
    private string _heading = "All films";

    public FilmsViewModel()
    {
        ShowEra(null);
    }
    [RelayCommand]
    private void ShowEra(Era? era)
    {
        var films = _allFilms
            .Where(f => era == null || f.Era == era)
            .OrderBy (f => f.Year);

        VisibleFilms.Clear();
        foreach (var film in films)
        {
            VisibleFilms.Add(film);
        }

        Heading = era?.ToString() ?? "All films";
    }
}
