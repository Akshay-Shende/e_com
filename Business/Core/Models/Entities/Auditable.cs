using Core.Interfaces.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models.Entities
{
    public class Auditable : Entity, IAuditable
    {
        public DateTimeOffset  CreatedOn { get; set; }
        public long            CreatedBy { get; set ; }
        public DateTimeOffset? UpdatedOn { get; set; }
        public long?           UpdatedBy { get; set; }
        public DateTimeOffset? DeletedOn { get; set; }
        public long?           DeletedBy { get; set; }
    }
}
