using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Vatsense.Core;
using Vatsense.Exceptions;
using Vatsense.Models.Confirmations;

namespace Vatsense.Services;

/// <inheritdoc/>
public sealed class ConfirmationService : IConfirmationService
{
    readonly Lazy<IConfirmationServiceWithRawResponse> _withRawResponse;

    /// <inheritdoc/>
    public IConfirmationServiceWithRawResponse WithRawResponse
    {
        get { return _withRawResponse.Value; }
    }

    readonly IVatSenseClient _client;

    /// <inheritdoc/>
    public IConfirmationService WithOptions(Func<ClientOptions, ClientOptions> modifier)
    {
        return new ConfirmationService(this._client.WithOptions(modifier));
    }

    public ConfirmationService(IVatSenseClient client)
    {
        _client = client;

        _withRawResponse = new(() =>
            new ConfirmationServiceWithRawResponse(client.WithRawResponse)
        );
    }

    /// <inheritdoc/>
    public async Task<ConfirmationResponse> Retrieve(
        ConfirmationRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        using var response = await this
            .WithRawResponse.Retrieve(parameters, cancellationToken)
            .ConfigureAwait(false);
        return await response.Deserialize(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<ConfirmationResponse> Retrieve(
        string confirmationNumber,
        ConfirmationRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                ConfirmationNumber = confirmationNumber,
            },
            cancellationToken
        );
    }
}

/// <inheritdoc/>
public sealed class ConfirmationServiceWithRawResponse : IConfirmationServiceWithRawResponse
{
    readonly IVatSenseClientWithRawResponse _client;

    /// <inheritdoc/>
    public IConfirmationServiceWithRawResponse WithOptions(
        Func<ClientOptions, ClientOptions> modifier
    )
    {
        return new ConfirmationServiceWithRawResponse(this._client.WithOptions(modifier));
    }

    public ConfirmationServiceWithRawResponse(IVatSenseClientWithRawResponse client)
    {
        _client = client;
    }

    /// <inheritdoc/>
    public async Task<HttpResponse<ConfirmationResponse>> Retrieve(
        ConfirmationRetrieveParams parameters,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrEmpty(parameters.ConfirmationNumber))
        {
            throw new VatSenseInvalidDataException(
                "'parameters.ConfirmationNumber' cannot be null or empty"
            );
        }

        HttpRequest<ConfirmationRetrieveParams> request = new()
        {
            Method = HttpMethod.Get,
            Params = parameters,
        };
        var response = await this._client.Execute(request, cancellationToken).ConfigureAwait(false);
        return new(
            response,
            async (token) =>
            {
                var deserialized = await response
                    .Deserialize<ConfirmationResponse>(token)
                    .ConfigureAwait(false);
                if (this._client.ResponseValidation)
                {
                    deserialized.Validate();
                }
                return deserialized;
            }
        );
    }

    /// <inheritdoc/>
    public Task<HttpResponse<ConfirmationResponse>> Retrieve(
        string confirmationNumber,
        ConfirmationRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();

        return this.Retrieve(
            parameters with
            {
                ConfirmationNumber = confirmationNumber,
            },
            cancellationToken
        );
    }
}
