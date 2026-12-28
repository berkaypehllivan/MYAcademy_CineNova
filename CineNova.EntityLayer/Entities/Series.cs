namespace CineNova.EntityLayer.Entities;

public class Series
{
    public int SeriesId { get; set; }
    public string SeriesName { get; set; }
    public string Description { get; set; }
    public int SeasonCount { get; set; }
    public int TotalEpisodeCount { get; set; }
    public double Rating { get; set; }
    public string ImageUrl { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; }
}
