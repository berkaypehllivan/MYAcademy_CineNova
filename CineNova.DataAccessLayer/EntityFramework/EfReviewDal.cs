using CineNova.DataAccessLayer.Abstract;
using CineNova.DataAccessLayer.Context;
using CineNova.DataAccessLayer.Repositories;
using CineNova.EntityLayer.Entities;

namespace CineNova.DataAccessLayer.EntityFramework;

public class EfReviewDal : GenericRepository<Review>, IReviewDal
{
    public EfReviewDal(MovieContext context) : base(context)
    {
    }
}
