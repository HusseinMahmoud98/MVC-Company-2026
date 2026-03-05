using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Models.Shared.Classes
{
    public abstract class BaseEntity<TKey>
    {
        public TKey Id { get; set; } //PK
        public int CreatedBy { get; set; } //User Id
        public DateTime? CreatedOn { get; set; }
        public int LastModifiedBy { get; set; } //UserId
        public DateTime? LastModifiedOn { get; set; }
        public bool IsDeleted { get; set; } //Soft Delete

    }
}
