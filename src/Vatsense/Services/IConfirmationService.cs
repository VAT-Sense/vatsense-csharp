using System;
using System.Threading;
using System.Threading.Tasks;
using Vatsense.Core;
using Vatsense.Models.Confirmations;

namespace Vatsense.Services;

/// <summary>
/// Confirmation numbers: the signed record behind each answered check.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public interface IConfirmationService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IConfirmationServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IConfirmationService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// The full record behind one of your confirmation numbers, with its signature and
    /// <c>intact</c>, which says whether the record still matches it. A lookup is never
    /// counted. A live key finds live records and a test key test ones; any other number
    /// is a 404.
    /// </summary>
    Task<ConfirmationResponse> Retrieve(
        ConfirmationRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(ConfirmationRetrieveParams, CancellationToken)"/>
    Task<ConfirmationResponse> Retrieve(
        string confirmationNumber,
        ConfirmationRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IConfirmationService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IConfirmationServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IConfirmationServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /confirmations/{confirmation_number}</c>, but is
    /// otherwise the same as <see cref="IConfirmationService.Retrieve(ConfirmationRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<ConfirmationResponse>> Retrieve(
        ConfirmationRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(ConfirmationRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<ConfirmationResponse>> Retrieve(
        string confirmationNumber,
        ConfirmationRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
