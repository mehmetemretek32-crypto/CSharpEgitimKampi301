using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace EntityLayer.Concrete
{
    public class Category
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; }
        public string CategoryStatus { get; set; }

        public List<Product> Products { get; set; }



    }
}
/*
 Field-Variable-Property
*/

/*
 * int x; ---> Field classın içine direkt tanımlanırsa field denir

int x; --> methodun içine tanımlanırsa variable denir

int X { get; set; } --> classın içine tanımlanırsa property denir
int X { get; set; } --> methodun içine tanımlanırsa local variable denir
*/
