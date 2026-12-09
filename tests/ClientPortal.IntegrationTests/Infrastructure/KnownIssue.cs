namespace ClientPortal.IntegrationTests.Infrastructure;

/// <summary>
/// Skip reasons for tests that describe intended behaviour not yet implemented.
/// Each one names an item in docs/REFACTORING_PLAN.md §2. Remove the Skip in the PR that fixes it.
/// </summary>
public static class KnownIssue
{
    public const string S2_TenantIsolation = "Plan S2: endpoint does not check that the resource belongs to the caller's client. Fixed in Phase 1.";
    public const string S4_ErrorLeak = "Plan S4: error responses include internal exception messages. Fixed in Phase 1.";
    public const string S7_SpoofableCreator = "Plan S7: unhold takes the audit 'creator' from the route. Fixed in Phase 1.";
    public const string S9_InactiveUsers = "Plan S9: inactive users (is_active = 0) can still log in. Fixed in Phase 1.";
    public const string B3_IsVoidBinding = "Plan B3: the 'isVoid' filter is bound from the 'isValid' query parameter. Fixed in Phase 1.";
    public const string B4_ContentType = "Plan B4: 'application/json; charset=utf-8' is rejected with 400. Fixed in Phase 1.";
    public const string B5_NotFoundAs401 = "Plan B5: a missing resource returns 401 instead of 404. Fixed in Phase 1.";
    public const string B9_NotFoundByMessage = "Plan B9: any exception whose message contains 'not found' becomes a 404. Fixed in Phase 1.";
}
