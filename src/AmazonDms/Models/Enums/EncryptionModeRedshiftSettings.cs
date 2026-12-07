using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// The type of server-side encryption that you want to use for your data. This encryption type is part of the endpoint settings or the extra connections attributes for Amazon S3. You can choose either SSE_S3 (the default) or SSE_KMS. For the ModifyEndpoint operation, you can change the existing value of the EncryptionMode parameter from SSE_KMS to SSE_S3. But you can’t change the existing value from SSE_S3 to SSE_KMS. To use SSE_S3, create an Identity and Access Management (IAM) role with a policy that allows "arn:aws:s3:::*" to use the following actions: "s3:PutObject", "s3:ListBucket"
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EncryptionModeRedshiftSettings>))]
public sealed class EncryptionModeRedshiftSettings : OpenStringEnum<EncryptionModeRedshiftSettings>
{
    private EncryptionModeRedshiftSettings(string value) : base(value)
    {
    }

    public static readonly EncryptionModeRedshiftSettings SseS3 = new("sse-s3");

    public static readonly EncryptionModeRedshiftSettings SseKms = new("sse-kms");

    public TResult Match<TResult>(Func<TResult> onSseS3, Func<TResult> onSseKms, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SseS3 => onSseS3(),
            _ when this == SseKms => onSseKms(),
            _ => otherwise(Value)
        };

    public void Match(Action onSseS3, Action onSseKms, Action<string> otherwise)
    {
        if (this == SseS3) onSseS3();
        else if (this == SseKms) onSseKms();
        else otherwise(Value);
    }
}
