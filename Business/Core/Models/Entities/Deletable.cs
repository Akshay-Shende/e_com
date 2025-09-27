using Core.Interfaces.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models.Entities
{
    public class Deletable : IDeletable
    {
        public DateTimeOffset? DeletedOn { get; set; }
        public long? DeletedBy { get; set; }
    }
}
