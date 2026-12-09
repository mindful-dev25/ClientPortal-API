namespace ClientPortal.Application.Common.Paging;

/// <summary>A grid request: the page to return plus the feature's own filter (for example an order search).</summary>
public sealed record GridQuery<TFilter>(PageRequest Paging, TFilter Filter);
