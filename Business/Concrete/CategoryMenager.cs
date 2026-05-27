using Business.Abstract;
using DataAccess.Abstract;
using Entities.Concrete;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class CategoryMenager : ICategoryService
    {
        ICategoryDal _categoryDal;

        public CategoryMenager(ICategoryDal categoryDal)
        {
            _categoryDal = categoryDal;
        }

        public List<Category> GetAll()
        {//iş kodları yazilir
            return _categoryDal.GetAll();
        }

        public List<Category> GetByCategoryId(int categoryId)
        {
            var category = _categoryDal.Get(c => c.CategoryId == categoryId);
            return category != null ? new List<Category> { category } : new List<Category>();
        }

        
    }
}
