using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreDomain
{
    public class BaseEntity<TId>//generis id . id değeri belli değil kullanan sınıf belirleyecek.
    {
        public TId Id { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime? UpdatedTime { get; set; }//? null geçilebılır alan denir
        public DateTime? DeletedTime { get; set; }
    }
}
