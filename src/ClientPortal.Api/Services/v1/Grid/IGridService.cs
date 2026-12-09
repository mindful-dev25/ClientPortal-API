namespace ClientPortal_API.Services.v1
{
    public interface IGridService<Result,SearchParams>
    {
        Task<Result> GetDataAsync(int clientId, SearchParams searchParams);
    }
}