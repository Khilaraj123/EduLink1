using System;
using System.Collections.Generic;
using System.Text;

namespace EduLink.Application.Common.Pagination
{
    public class PaginationParams
    {
        public int PageNumber { get; set; } = 1;

        private int _pageSize = 10;

        public int MaxPageSize { get; set; } = 100;

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value > MaxPageSize || value < 1) ? MaxPageSize : value;
        }
    }
}
