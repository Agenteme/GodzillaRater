namespace GodzillaRater.Models;

public class Film
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int Year { get; set; }
    public Era Era { get; set; }
    public string Description { get; set; } = "";
    public string? PosterPath { get; set; }
    public int? Rating { get; set; }
}