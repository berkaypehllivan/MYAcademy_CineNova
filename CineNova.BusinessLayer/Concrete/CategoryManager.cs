using CineNova.BusinessLayer.Abstract;
using CineNova.DataAccessLayer.Abstract;
using CineNova.EntityLayer.Entities;

namespace CineNova.BusinessLayer.Concrete;

public class CategoryManager : ICategoryService
{
    private readonly ICategoryDal _categoryDal;

    public CategoryManager(ICategoryDal categoryDal)
    {
        _categoryDal = categoryDal;
    }

    public void TCreate(Category entity)
    {
        if (entity.CategoryName is not null && entity.CategoryName.Length > 0 && entity.Icon is not "")
            _categoryDal.Create(entity);
        else
        {

        }

    }

    public void TDelete(int id)
    {
        if (id > 0)
            _categoryDal.Delete(id);
        else
        {

        }
    }

    public List<Category> TGetAll()
    {
        return _categoryDal.GetAll();
    }

    public Category TGetById(int id)
    {
        return _categoryDal.GetById(id);
    }

    public void TUpdate(Category entity)
    {
        if(entity.Icon is not null && entity.CategoryName is not null && entity.CategoryName.Length > 2)
            _categoryDal.Update(entity);
        else
        {

        }
    }
}
