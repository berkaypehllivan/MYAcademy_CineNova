using CineNova.EntityLayer.Entities;

namespace CineNova.BusinessLayer.Abstract;

public interface IMovieService : IGenericService<Movie>
{
    public List<Movie> TGetAllMoviesWithCategory();
}
