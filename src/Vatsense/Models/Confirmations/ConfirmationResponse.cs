using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Vatsense.Core;

namespace Vatsense.Models.Confirmations;

/// <summary>
/// A confirmation record, in the API's envelope.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ConfirmationResponse, ConfirmationResponseFromRaw>))]
public sealed record class ConfirmationResponse : JsonModel
{
    /// <summary>
    /// The HTTP status code.
    /// </summary>
    public long? Code
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("code");
        }
        init { this._rawData.Set("code", value); }
    }

    public Confirmation? Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Confirmation>("data");
        }
        init { this._rawData.Set("data", value); }
    }

    /// <summary>
    /// Whether the request succeeded.
    /// </summary>
    public bool? Success
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("success");
        }
        init { this._rawData.Set("success", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Code;
        this.Data?.Validate();
        _ = this.Success;
    }

    public ConfirmationResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ConfirmationResponse(ConfirmationResponse other)
        : base(other) { }
#pragma warning restore CS8618

    public ConfirmationResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ConfirmationResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ConfirmationResponseFromRaw.FromRawUnchecked"/>
    public static ConfirmationResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ConfirmationResponseFromRaw : IFromRawJson<ConfirmationResponse>
{
    /// <inheritdoc/>
    public ConfirmationResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ConfirmationResponse.FromRawUnchecked(rawData);
}
