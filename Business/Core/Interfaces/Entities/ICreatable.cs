using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces.Entities
{
    public interface ICreatable
    {
        public DateTimeOffset CreatedOn { get; set; }
        public long           CreatedBy { get; set; }
    }
}
