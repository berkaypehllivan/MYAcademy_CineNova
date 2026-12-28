using CineNova.EntityLayer.Entities;

namespace CineNova.DataAccessLayer.Abstract;

public interface ISeriesDal : IGenericDal<Series>
{
    List<Series> GetAllSeriesesWithCategory();
}
