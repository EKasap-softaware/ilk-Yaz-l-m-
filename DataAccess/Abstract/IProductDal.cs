using Core.DataAccess;
using Entities.Concrete;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Abstract
{ //inteface methodları defult olarak publicttir.Ama intefacesin kendisinmi public yazmlaıyız.
    public interface IProductDal : IEntityRepository<Product>

    {
     List<ProductDetailDto> GetProductDetailDtos();

    }
}
