using CoreAbstractions.Paging;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorePersistence.Paging
{
    public static class IQueryablePaginateExtensions
    {

        public static async Task<IPaginate<T>> ToPaginateAsync<T>(this IQueryable<T> source, int pageIndex, int pageSize, CancellationToken cancellationToken = default)
        {
            var count = await source.CountAsync(cancellationToken);//count sayar ef methodu 

            var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
            return new Paginate<T>(count, pageIndex, pageSize, items);//ef methodu skip sorgudan n kaydı atlama 
        }

        public static IPaginate<T> ToPaginate<T>(this IQueryable<T> source, int pageIndex, int pageSize)//asenkron olamayn hali 
        {
            var count = source.Count();

            var items = source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            return new Paginate<T>(count, pageIndex, pageSize, items);
        }
    }
   
}
