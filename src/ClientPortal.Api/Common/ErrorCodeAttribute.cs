namespace ClientPortal.Api.Common;

/// <summary>
/// The v1 error contract of an action or controller, used by <see cref="ApiExceptionHandler"/>.
/// <para>
/// <see cref="Code"/> is the <c>errorCode</c> of every item, for example <c>ASN_GET</c>. Without the attribute
/// the code describes the error type (<c>NOT_FOUND</c>, ...).
/// </para>
/// <para>
/// When <see cref="Message"/> is set, the body has the two items v1 actions built by hand: first a fixed
/// summary (<see cref="Message"/>, <see cref="Details"/>), then the error itself. Migrated actions set it so
/// the frontend sees the same body as before.
/// </para>
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true)]
public sealed class ErrorCodeAttribute(string code) : Attribute
{
    public string Code { get; } = code;

    /// <summary>The summary item's <c>errorMessage</c>, for example "Error getting facilities.".</summary>
    public string? Message { get; set; }

    /// <summary>
    /// The summary item's <c>errorDetails</c>, for example "An error occurred while getting facilities".
    /// <c>{name}</c> is replaced with the route value of that name, for example <c>{client_id}</c>.
    /// </summary>
    public string? Details { get; set; }
}
