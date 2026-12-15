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
        public BaseEntity()
        {
                Id= default(TId);//default(TId) = TId türünün varsayılan değerini döndürür. Örneğin, int türü için 0, string türü için null vb.
        }
        public BaseEntity(TId id)
        {
            Id = id;
        }
    }
}
