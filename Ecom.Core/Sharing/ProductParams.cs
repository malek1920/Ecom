using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Sharing
{
    public class ProductParams
    {
        //string sort, int? CategoryId, int pageSize, int PageNumber
        public string Sort { get; set; }
        public int? CategoryId { get; set; }

        public int TotatlCount { get; set; }

        public string Search { get; set; }
        public int MaxPageSize => 6;
        private int _pageSize = 3;

        public int pageSize
        {
            get { return _pageSize; }
            set { _pageSize = Math.Clamp(value, 1, MaxPageSize); }
        }
        [System.ComponentModel.DataAnnotations.Range(1, 1000000)]
        public int PageNumber { get; set; } = 1;

    }
}
