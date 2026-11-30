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
/// The signed record behind a confirmation number.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Confirmation, ConfirmationFromRaw>))]
public sealed record class Confirmation : JsonModel
{
    /// <summary>
    /// The confirmation number, <c>VS-</c> (or <c>VS-TEST-</c> for a test key) and three groups of four.
    /// </summary>
    public string? ConfirmationNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("confirmation_number");
        }
        init { this._rawData.Set("confirmation_number", value); }
    }

    /// <summary>
    /// When the number was issued (UTC, ISO 8601 with microseconds).
    /// </summary>
    public string? IssuedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("issued_at");
        }
        init { this._rawData.Set("issued_at", value); }
    }

    /// <summary>
    /// Your account's id.
    /// </summary>
    public long? AccountId
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("account_id");
        }
        init { this._rawData.Set("account_id", value); }
    }

    /// <summary>
    /// The checking request's id, as its <c>X-Request-Id</c> header gave it.
    /// </summary>
    public string? RequestId
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("request_id");
        }
        init { this._rawData.Set("request_id", value); }
    }

    /// <summary>
    /// Whether a test key made the check.
    /// </summary>
    public bool? Test
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("test");
        }
        init { this._rawData.Set("test", value); }
    }

    /// <summary>
    /// <c>vat</c> or <c>eori</c>.
    /// </summary>
    public string? Kind
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("kind");
        }
        init { this._rawData.Set("kind", value); }
    }

    /// <summary>
    /// The number checked, with its country code.
    /// </summary>
    public string? Number
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("number");
        }
        init { this._rawData.Set("number", value); }
    }

    /// <summary>
    /// The requester VAT number sent with the check, if any.
    /// </summary>
    public string? RequesterNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("requester_number");
        }
        init { this._rawData.Set("requester_number", value); }
    }

    /// <summary>
    /// The answer: whether the number was valid.
    /// </summary>
    public bool? Valid
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("valid");
        }
        init { this._rawData.Set("valid", value); }
    }

    /// <summary>
    /// The company name as the answer gave it.
    /// </summary>
    public string? CompanyName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("company_name");
        }
        init { this._rawData.Set("company_name", value); }
    }

    /// <summary>
    /// The company address as the answer gave it.
    /// </summary>
    public string? CompanyAddress
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("company_address");
        }
        init { this._rawData.Set("company_address", value); }
    }

    /// <summary>
    /// The official consultation number, when the check had one.
    /// </summary>
    public string? ConsultationNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("consultation_number");
        }
        init { this._rawData.Set("consultation_number", value); }
    }

    /// <summary>
    /// Which official service answered, such as <c>vies</c> or <c>gb</c>.
    /// </summary>
    public string? Source
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("source");
        }
        init { this._rawData.Set("source", value); }
    }

    /// <summary>
    /// How the source was reached, where recorded.
    /// </summary>
    public string? Method
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("method");
        }
        init { this._rawData.Set("method", value); }
    }

    /// <summary>
    /// The national register that answered, where one did.
    /// </summary>
    public string? Register
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("register");
        }
        init { this._rawData.Set("register", value); }
    }

    /// <summary>
    /// The date of the register's copy that answered, where one did.
    /// </summary>
    public string? RegisterVersion
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("register_version");
        }
        init { this._rawData.Set("register_version", value); }
    }

    /// <summary>
    /// When the source gave the answer (UTC, ISO 8601 with microseconds).
    /// </summary>
    public string? SourceAnsweredAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("source_answered_at");
        }
        init { this._rawData.Set("source_answered_at", value); }
    }

    /// <summary>
    /// Whether the answer was served from a recent answer instead of a fresh call.
    /// </summary>
    public bool? ServedFromCache
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("served_from_cache");
        }
        init { this._rawData.Set("served_from_cache", value); }
    }

    /// <summary>
    /// The overall company details match result, when the check sent <c>match_</c> details.
    /// </summary>
    public string? MatchResult
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("match_result");
        }
        init { this._rawData.Set("match_result", value); }
    }

    /// <summary>
    /// The version of the signing key.
    /// </summary>
    public long? KeyVersion
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("key_version");
        }
        init { this._rawData.Set("key_version", value); }
    }

    /// <summary>
    /// The record's format version.
    /// </summary>
    public long? Format
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("format");
        }
        init { this._rawData.Set("format", value); }
    }

    /// <summary>
    /// Format 2: the salted digest of the account link.
    /// </summary>
    public string? AccountCommitment
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("account_commitment");
        }
        init { this._rawData.Set("account_commitment", value); }
    }

    /// <summary>
    /// Format 2: the salt of the account link (base64).
    /// </summary>
    public string? AccountSalt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("account_salt");
        }
        init { this._rawData.Set("account_salt", value); }
    }

    /// <summary>
    /// Format 2: the salted digest of the company name and address.
    /// </summary>
    public string? CompanyDigest
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("company_digest");
        }
        init { this._rawData.Set("company_digest", value); }
    }

    /// <summary>
    /// Format 2: the salt of the company details (base64); null once they were removed.
    /// </summary>
    public string? CompanySalt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("company_salt");
        }
        init { this._rawData.Set("company_salt", value); }
    }

    /// <summary>
    /// The SHA-256 of the signed record (hex).
    /// </summary>
    public string? Digest
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("digest");
        }
        init { this._rawData.Set("digest", value); }
    }

    /// <summary>
    /// The Ed25519 signature of the digest (base64).
    /// </summary>
    public string? Signature
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("signature");
        }
        init { this._rawData.Set("signature", value); }
    }

    /// <summary>
    /// Whether the stored record still matches its signature.
    /// </summary>
    public bool? Intact
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("intact");
        }
        init { this._rawData.Set("intact", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ConfirmationNumber;
        _ = this.IssuedAt;
        _ = this.AccountId;
        _ = this.RequestId;
        _ = this.Test;
        _ = this.Kind;
        _ = this.Number;
        _ = this.RequesterNumber;
        _ = this.Valid;
        _ = this.CompanyName;
        _ = this.CompanyAddress;
        _ = this.ConsultationNumber;
        _ = this.Source;
        _ = this.Method;
        _ = this.Register;
        _ = this.RegisterVersion;
        _ = this.SourceAnsweredAt;
        _ = this.ServedFromCache;
        _ = this.MatchResult;
        _ = this.KeyVersion;
        _ = this.Format;
        _ = this.AccountCommitment;
        _ = this.AccountSalt;
        _ = this.CompanyDigest;
        _ = this.CompanySalt;
        _ = this.Digest;
        _ = this.Signature;
        _ = this.Intact;
    }

    public Confirmation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Confirmation(Confirmation other)
        : base(other) { }
#pragma warning restore CS8618

    public Confirmation(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Confirmation(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ConfirmationFromRaw.FromRawUnchecked"/>
    public static Confirmation FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ConfirmationFromRaw : IFromRawJson<Confirmation>
{
    /// <inheritdoc/>
    public Confirmation FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Confirmation.FromRawUnchecked(rawData);
}
