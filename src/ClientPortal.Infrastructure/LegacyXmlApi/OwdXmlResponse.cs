using System.Xml;
using System.Xml.Linq;
using ClientPortal.Application.Common.Exceptions;
using ClientPortal.Infrastructure.Sql;

namespace ClientPortal.Infrastructure.LegacyXmlApi;

/// <summary>Reads an <c>OWD_API_RESPONSE</c> and turns its error states into typed exceptions.</summary>
public static class OwdXmlResponse
{
    public const string ServiceName = "The OWD XML API";

    /// <summary>
    /// Returns the parsed document when <c>results</c> is not <c>ERROR</c>. An <c>ERROR</c> with a
    /// "not found / does not exist" message is a <see cref="NotFoundException"/> (404); any other <c>ERROR</c>
    /// is the API rejecting the request, a <see cref="RequestValidationException"/> (400, as the legacy
    /// services returned). A response that is not an OWD response is an <see cref="ExternalServiceException"/> (502).
    /// </summary>
    public static XDocument EnsureSuccess(string responseXml)
    {
        XDocument document;
        try
        {
            document = XDocument.Parse(responseXml);
        }
        catch (XmlException ex)
        {
            throw new ExternalServiceException(ServiceName, ex);
        }

        var response = document.Descendants("OWD_API_RESPONSE").FirstOrDefault()
            ?? throw new ExternalServiceException(ServiceName, new InvalidOperationException("The response has no OWD_API_RESPONSE element."));

        if (string.Equals((string?)response.Attribute("results"), "ERROR", StringComparison.Ordinal))
        {
            var message = (string?)response.Attribute("error_response");
            if (string.IsNullOrWhiteSpace(message))
            {
                message = "The XML API rejected the request.";
            }

            if (StoredProcedureErrors.IsNotFound(message))
            {
                throw new NotFoundException(message);
            }

            throw new RequestValidationException(message);
        }

        return document;
    }
}
