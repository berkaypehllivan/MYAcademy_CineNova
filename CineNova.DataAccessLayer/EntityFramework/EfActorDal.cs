using CineNova.DataAccessLayer.Abstract;
using CineNova.DataAccessLayer.Context;
using CineNova.DataAccessLayer.Repositories;
using CineNova.EntityLayer.Entities;

namespace CineNova.DataAccessLayer.EntityFramework;

public class EfActorDal : GenericRepository<Actor>, IActorDal
{
    public EfActorDal(MovieContext context) : base(context)
    {
    }
}
