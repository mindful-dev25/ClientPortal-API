using System.Net;
using System.Text.Json;
using ClientPortal.IntegrationTests.Infrastructure;
using ClientPortal_API.DTOs.v1;
using NSubstitute;

namespace ClientPortal.IntegrationTests.Characterization;

public sealed class GridTests : IClassFixture<ClientPortalApiFactory>
{
    private const int OwnClient = 7;
    private const int OtherClient = 8;
    private const string Paging = "page=1&pageSize=10";

    private readonly ClientPortalApiFactory _factory;

    public GridTests(ClientPortalApiFactory factory)
    {
        _factory = factory;
        _factory.ResetFakes();
    }

    [Fact]
    public async Task Inventory_grid_returns_items_and_an_X_Pagination_header()
    {
        _factory.InventoryGrid
            .GetDataAsync(OwnClient, Arg.Any<GridDTO.GetInventoryGridSearchParameters>())
            .Returns(Page(new GridDTO.GetInventory(), new GridDTO.GetInventory()));
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/client-portal/v1/inventory/client/{OwnClient}?{Paging}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, (await response.ReadJsonAsync()).GetArrayLength());
        AssertPaginationHeader(response, expectedTotalRows: 2);
    }

    [Fact]
    public async Task Inventory_grid_for_another_client_returns_401_without_calling_the_service()
    {
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/client-portal/v1/inventory/client/{OtherClient}?{Paging}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Empty(_factory.InventoryGrid.ReceivedCalls());
    }

    [Fact]
    public async Task Order_grid_returns_items_and_an_X_Pagination_header()
    {
        _factory.OrderGrid
            .GetDataAsync(OwnClient, Arg.Any<GridDTO.GetOrderGridSearchParameters>())
            .Returns(Page(new GridDTO.GetOrder { OrderId = 1, ClientId = OwnClient }));
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/client-portal/v1/orders/client/{OwnClient}?{Paging}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, (await response.ReadJsonAsync()).GetArrayLength());
        AssertPaginationHeader(response, expectedTotalRows: 1);
    }

    [Fact]
    public async Task Order_grid_with_no_items_returns_204()
    {
        _factory.OrderGrid
            .GetDataAsync(OwnClient, Arg.Any<GridDTO.GetOrderGridSearchParameters>())
            .Returns(new GridResult<GridDTO.GetOrder> { Items = new List<GridDTO.GetOrder>() });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/client-portal/v1/orders/client/{OwnClient}?{Paging}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.True(response.Headers.Contains("X-Pagination"));
    }

    [Fact]
    public async Task Order_grid_passes_query_filters_to_the_service()
    {
        _factory.OrderGrid
            .GetDataAsync(OwnClient, Arg.Any<GridDTO.GetOrderGridSearchParameters>())
            .Returns(Page(new GridDTO.GetOrder()));
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync(
            $"/api/client-portal/v1/orders/client/{OwnClient}?page=2&pageSize=25&sortBy=shipDate&sortDirection=desc&orderRef=REF-1&isHeld=true&sku=SKU-9");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await _factory.OrderGrid.Received(1).GetDataAsync(OwnClient, Arg.Is<GridDTO.GetOrderGridSearchParameters>(p =>
            p.PageNumber == 2 &&
            p.PageSize == 25 &&
            p.SortBy == "shipDate" &&
            p.SortDirection == "desc" &&
            p.OrderReference == "REF-1" &&
            p.IsHeld == true &&
            p.Sku == "SKU-9"));
    }

    [Fact]
    public async Task Order_grid_with_an_unknown_sort_field_returns_500()
    {
        // Current behaviour: validation failures surface as 500, not 400. Phase 3 moves this to a 400.
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/client-portal/v1/orders/client/{OwnClient}?{Paging}&sortBy=password");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Empty(_factory.OrderGrid.ReceivedCalls());
    }

    [Fact]
    public async Task Asn_grid_returns_items_and_an_X_Pagination_header()
    {
        _factory.AsnGrid
            .GetDataAsync(OwnClient, Arg.Any<GridDTO.GetAsnGridSearchParameters>())
            .Returns(Page(new GridDTO.GetAsn { Id = 1, ClientId = OwnClient }));
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/client-portal/v1/asn/client/{OwnClient}?{Paging}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, (await response.ReadJsonAsync()).GetArrayLength());
        AssertPaginationHeader(response, expectedTotalRows: 1);
    }

    private static GridResult<T> Page<T>(params T[] items) => new()
    {
        Items = items.ToList(),
        CurrentPage = 1,
        PageSize = 10,
        TotalRows = items.Length,
        TotalPages = 1,
        IsLastPage = true,
    };

    [Theory]
    [InlineData("isVoid=true")]
    [InlineData("isValid=true")] // deprecated alias, still accepted
    public async Task Order_grid_void_filter_reaches_the_service(string filter)
    {
        // Plan B3: the void filter used to bind only from "isValid".
        _factory.OrderGrid
            .GetDataAsync(OwnClient, Arg.Any<GridDTO.GetOrderGridSearchParameters>())
            .Returns(Page(new GridDTO.GetOrder()));
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/client-portal/v1/orders/client/{OwnClient}?{Paging}&{filter}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await _factory.OrderGrid.Received(1).GetDataAsync(OwnClient, Arg.Is<GridDTO.GetOrderGridSearchParameters>(p => p.IsVoid == true));
    }

    private static void AssertPaginationHeader(HttpResponseMessage response, int expectedTotalRows)
    {
        Assert.True(response.Headers.TryGetValues("X-Pagination", out var values), "X-Pagination header missing");
        using var header = JsonDocument.Parse(values!.Single());

        // The header is serialized with default (PascalCase) names.
        Assert.Equal(1, header.RootElement.GetProperty("CurrentPage").GetInt32());
        Assert.Equal(10, header.RootElement.GetProperty("PageSize").GetInt32());
        Assert.Equal(expectedTotalRows, header.RootElement.GetProperty("TotalRows").GetInt32());
        Assert.Equal(1, header.RootElement.GetProperty("TotalPages").GetInt32());
        Assert.True(header.RootElement.GetProperty("IsLastPage").GetBoolean());
    }
}
