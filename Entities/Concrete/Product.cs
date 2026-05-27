using Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Concrete
{
    public class Product:IEntity//Public bu classa diğer katmanlarda ulaşabilsin diye yazılır.
    {
        [Key]
        public int ProductID { get; set; }
        public int CategoryID { get; set; }
        public String  ProductName { get; set; }
        public  short  UnitsInStock { get; set; }
        public decimal  UnitPrice { get; set; }
    }
}
