using CommunityToolkit.Mvvm.ComponentModel;

namespace GodzillaRater.Models;

public class Film : ObservableObject
{
    private double? _rating;

    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int Year { get; set; }
    public Era Era { get; set; }
    public string Description { get; set; } = "";
    public string? PosterPath { get; set; }

    public double? Rating
    {
        get => _rating;
        set => SetProperty(ref _rating, value);
    }
}