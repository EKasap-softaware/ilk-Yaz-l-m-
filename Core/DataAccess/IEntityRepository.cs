
using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Core.DataAccess
{  //Generic Constrain 
    //class referans tip
    //Ientitiy olabilir veya IEntity e implemente eden bir nesne olabilir.
    //newlenebilir olmalı
    public interface IEntityRepository<T> where T : class, IEntity,new()
    {

        List<T> GetAll(Expression<Func<T,bool>>filter=null);//bu Expression işlemi filtreleme işlem için kullanılır.
        T Get(Expression<Func<T, bool>> filter = null);
        void Add(T entity);
        void Update(T entity);
         
        void Delete(T entity);
       
    }
}
