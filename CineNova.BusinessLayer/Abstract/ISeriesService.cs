using CineNova.EntityLayer.Entities;

namespace CineNova.BusinessLayer.Abstract;

public interface ISeriesService : IGenericService<Series>
{
    public List<Series> TGetAllSeriesesWithCategory();
}
