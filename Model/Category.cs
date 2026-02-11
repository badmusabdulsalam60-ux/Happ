using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HApp.Model
{
    public class Category
    {
        public int Id {get;set;}
        public string Name {get;set;} = default!;
        public string Description {get;set;} = default!;
        public decimal Price {get;set;}
    }
}