using Core.Interfaces.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models.Entities
{
    public class Updatable :IUpdatable
    {
        public DateTimeOffset? UpdatedOn { get; set; }
        public long?           UpdatedBy { get; set; }
    }
}
