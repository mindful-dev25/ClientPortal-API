namespace ClientPortal.Api.Common;

/// <summary>
/// The <c>errorCode</c> that <see cref="ApiExceptionHandler"/> puts in error bodies for this action or
/// controller, for example <c>[ErrorCode("ASN_GET")]</c>. Keeps the v1 per-action codes when an action
/// stops catching its own exceptions. Without it the code describes the error type (<c>NOT_FOUND</c>, ...).
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true)]
public sealed class ErrorCodeAttribute(string code) : Attribute
{
    public string Code { get; } = code;
}
