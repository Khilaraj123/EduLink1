namespace EduLink.Application.Common.Models
{
    public class PaginatedList<T>
    {
        public IReadOnlyCollection<T> Items { get; }
        public int PageNumber { get; }
        public int PageSize { get; }
        public int TotalCount { get; }
        public int TotalPages { get; }
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;

        public PaginatedList(
            IReadOnlyCollection<T> items, 
            int pageNumber, 
            int pageSize, 
            int totalCount)
        {
            Items = items;
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalCount = totalCount;
            TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
        }

        public static PaginatedList<T> Create(
            IReadOnlyCollection<T> items,
            int totalCount,
            int pageNumber,
            int pageSize
            )
        {
            return new PaginatedList<T>(
                items,
                totalCount,
                pageNumber,
                pageSize
                );
        }
    }
}
