using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreAbstractions.Paging
{
    public abstract class BasePageableModel
    {
        //abstact : sonradan tamamlanacak //abstarct classtan nesne uretılemez //•	Kalıtım için vardır: Sadece diğer sınıflara temel (şablon) olmak için yazılır 
        public int PageIndex { get; set; }

        public int PageSize { get; set; }

        public int TotalCount { get; set; }

        public int TotalPages { get; set; }

        public bool HasPrevious { get; set; }

        public bool HasNext { get; set; }
    }
}
