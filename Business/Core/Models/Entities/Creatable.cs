using Core.Interfaces.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models.Entities
{
    public class Creatable : ICreatable
    {
        public DateTimeOffset CreatedOn { get ; set; }
        public long           CreatedBy { get ; set ; }
    }
}
