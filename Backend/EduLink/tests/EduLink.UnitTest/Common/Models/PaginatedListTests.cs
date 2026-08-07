using EduLink.Application.Common.Models;
using EduLink.Application.Common.Pagination;

namespace EduLink.UnitTest.Common.Models;

public class PaginatedListTests
{
    [Fact]
    public void Constructor_ComputesTotalPages()
    {
        var list = new PaginatedList<int>(
            new[] { 1, 2, 3, 4, 5 },
            pageNumber: 1,
            pageSize: 10,
            totalCount: 25);

        Assert.Equal(5, list.Items.Count);
        Assert.Equal(1, list.PageNumber);
        Assert.Equal(10, list.PageSize);
        Assert.Equal(25, list.TotalCount);
        Assert.Equal(3, list.TotalPages);
        Assert.False(list.HasPreviousPage);
        Assert.True(list.HasNextPage);
    }

    [Fact]
    public void Constructor_ExactDivision_ComputesTotalPagesCorrectly()
    {
        var list = new PaginatedList<int>(
            Array.Empty<int>(),
            pageNumber: 1,
            pageSize: 10,
            totalCount: 20);

        Assert.Equal(2, list.TotalPages);
    }

    [Fact]
    public void Constructor_EmptyCollection_HasZeroTotalPages()
    {
        var list = new PaginatedList<int>(
            Array.Empty<int>(),
            pageNumber: 1,
            pageSize: 10,
            totalCount: 0);

        Assert.Equal(0, list.TotalPages);
        Assert.False(list.HasNextPage);
    }

    [Fact]
    public void Constructor_OnFirstPage_HasNoPreviousPage()
    {
        var list = new PaginatedList<int>(
            Array.Empty<int>(),
            pageNumber: 1,
            pageSize: 10,
            totalCount: 50);

        Assert.False(list.HasPreviousPage);
    }

    [Fact]
    public void Constructor_OnMiddlePage_HasBothPreviousAndNextPages()
    {
        var list = new PaginatedList<int>(
            Array.Empty<int>(),
            pageNumber: 3,
            pageSize: 10,
            totalCount: 50);

        Assert.True(list.HasPreviousPage);
        Assert.True(list.HasNextPage);
    }

    [Fact]
    public void Constructor_OnLastPage_HasNoNextPage()
    {
        var list = new PaginatedList<int>(
            Array.Empty<int>(),
            pageNumber: 5,
            pageSize: 10,
            totalCount: 50);

        Assert.True(list.HasPreviousPage);
        Assert.False(list.HasNextPage);
    }

    [Fact]
    public void Constructor_NullItems_IsNotThrownAndKeepsReference()
    {
        var list = new PaginatedList<int>(null!, 1, 10, 0);

        Assert.Null(list.Items);
    }

    [Fact]
    public void Create_MapsArgumentsInDeclaredOrder()
    {
        var list = PaginatedList<int>.Create(
            items: new[] { 1, 2, 3 },
            totalCount: 100,
            pageNumber: 2,
            pageSize: 20);

        Assert.Equal(2, list.PageNumber);
        Assert.Equal(20, list.PageSize);
        Assert.Equal(100, list.TotalCount);
        Assert.Equal(5, list.TotalPages);
    }
}

public class PaginationParamsTests
{
    [Fact]
    public void Defaults_ArePageNumberOneAndPageSizeTen()
    {
        var p = new PaginationParams();

        Assert.Equal(1, p.PageNumber);
        Assert.Equal(10, p.PageSize);
        Assert.Equal(100, p.MaxPageSize);
    }

    [Fact]
    public void PageSize_SettingWithinRange_IsKept()
    {
        var p = new PaginationParams { PageSize = 25 };

        Assert.Equal(25, p.PageSize);
    }

    [Fact]
    public void PageSize_SettingAboveMax_IsClampedToMax()
    {
        var p = new PaginationParams { PageSize = 500 };

        Assert.Equal(100, p.PageSize);
    }

    [Fact]
    public void PageSize_SettingZeroOrNegative_IsClampedToMax()
    {
        var p = new PaginationParams { PageSize = 0 };

        Assert.Equal(100, p.PageSize);
    }

    [Fact]
    public void PageSize_SettingNegative_IsClampedToMax()
    {
        var p = new PaginationParams { PageSize = -5 };

        Assert.Equal(100, p.PageSize);
    }

    [Fact]
    public void PageNumber_CanBeSetArbitrarily()
    {
        var p = new PaginationParams { PageNumber = 7 };

        Assert.Equal(7, p.PageNumber);
    }
}
