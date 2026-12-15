using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreAbstractions.Paging
{
    public interface IPaginate<T>
    {

        int PageIndex { get; }//sadece oknabılır ayarlanamaz

        int PageSize { get; }//sayfa boyutu

        int TotalCount { get; }//toplam kayıt sayısı

        int TotalPages { get; }//toplam sayfa sayısı

        IList<T> Items { get; }//liste turunde kayıtları döner

        bool HasPrevious { get; }//önceki sayfa var mı yok mu

        bool HasNext { get; }//sonraki sayfa var mı yok mu

    }
}
