using DataAccess.Abstract;
using Entities.Concrete;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concrete.InMemory
{
    public class InMemoryProductDal : IProductDal
    {
        List<Product>_products;
        public InMemoryProductDal()
        { // VERİTABANINDAN GELİYORMUŞ GİBİ BELLEKTEN NESNE OLUŞTURDU.
            _products = new List<Product> {new Product{ CategoryID=1,ProductID=1,UnitsInStock=100,ProductName="pc",UnitPrice=35000},
            new Product{ CategoryID=1,ProductID=2,UnitsInStock=80,ProductName="RAM",UnitPrice=3000},
            new Product{ CategoryID=1,ProductID=3,UnitsInStock=10000,ProductName="ssd",UnitPrice=800},
            new Product{ CategoryID=1,ProductID=4,UnitsInStock=8,ProductName="Ekran KARTI",UnitPrice=15000},
            new Product{ CategoryID=1,ProductID=5,UnitsInStock=10000,ProductName="KLAVYE",UnitPrice=900},

            };
        }
        public void Add(Product product)
        {
            _products.Add(product);
        }

        public void Delete(Product product)
        {//linq kullandık.SingleOrDefault foreac ile geziceğimize bize istediğimizi dizinin içinden tak diye verir)
            Product silme=_products.SingleOrDefault(p=>p.ProductID==product.ProductID);
           
            _products.Remove(product);//BU TEK BAŞINA   SİLMEZ ÇÜNKÜ REFERANS TİPLİ OLDUĞU İÇİN ADRESLERİ GÖREMEZ.
        }

        public Product Get()
        {
            throw new NotImplementedException();
        }

        public Product Get(Expression<Func<Product, bool>> filter = null)
        {
            throw new NotImplementedException();
        }

        public List<Product> GetAll()
        {
            return _products;
        }

        public List<Product> GetAll(Expression<Func<Product, bool>> filter = null)
        {
            throw new NotImplementedException();
        }

        public List<Product> GetAllByCategory(int categoryId)//katagorilere göre filtreler
        { return _products.Where(p=>p.CategoryID==categoryId).ToList();//where parantez içindeki şartı uyan bütün
                                                                       //elemanları yeni bir liste haline getir ve döndürür.  

        }

        public List<ProductDetailDto> GetProductDetailDtos()
        {
            throw new NotImplementedException();
        }

        public void Update(Product product)
        {
            Product update = _products.SingleOrDefault(p => p.ProductID == product.ProductID);
            update.ProductName= product.ProductName;
            update.UnitPrice= product.UnitPrice;
            update.UnitsInStock= product.UnitsInStock;
            update.CategoryID = product.CategoryID;
          
          
        }
    }
}
