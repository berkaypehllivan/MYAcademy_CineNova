using CineNova.EntityLayer.Entities;

namespace CineNova.DataAccessLayer.Abstract;

public interface IMovieDal : IGenericDal<Movie>
{
    List<Movie> GetAllMoviesWithCategory();
}
