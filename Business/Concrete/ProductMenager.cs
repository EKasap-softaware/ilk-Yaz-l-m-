using Business.Abstract;
using DataAccess.Abstract;
using DataAccess.Concrete.InMemory;
using Entities.Concrete;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class ProductMenager : IProductService
    {
        IProductDal _IproductDal;

        public ProductMenager(IProductDal iproductDal)
        {
            _IproductDal = iproductDal;
        }

        public List<Product> GetAll()
        {//Burda artık iş kodları olacak.
            return _IproductDal.GetAll();
           
        }

        public List<Product> GetAllByCategoryID(int id)
        {
            return _IproductDal.GetAll(p=>p.CategoryID == id);
        }

        public List<Product> GetByUnıtPrıce(decimal min, decimal max)
        {
            return _IproductDal.GetAll(p => p.UnitPrice >= min && p.UnitPrice <= max);
        }

        public List<ProductDetailDto> GetProductDetailDtos()
        {return _IproductDal.GetProductDetailDtos();    
        }
    }
}
