using System;
using System.Text.Json.Serialization;
using AmazonDms.Core.Enum;

namespace AmazonDms.Models.Enums;

/// <summary>
/// A value that enables DMS to specify a predefined (canned) access control list for objects created in an Amazon S3 bucket as .csv or .parquet files. For more information about Amazon S3 canned ACLs, see Canned ACL in the Amazon S3 Developer Guide. The default value is NONE. Valid values include NONE, PRIVATE, PUBLIC_READ, PUBLIC_READ_WRITE, AUTHENTICATED_READ, AWS_EXEC_READ, BUCKET_OWNER_READ, and BUCKET_OWNER_FULL_CONTROL.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CannedAclForObjects>))]
public sealed class CannedAclForObjects : OpenStringEnum<CannedAclForObjects>
{
    private CannedAclForObjects(string value) : base(value)
    {
    }

    public static readonly CannedAclForObjects None = new("none");

    public static readonly CannedAclForObjects Private = new("private");

    public static readonly CannedAclForObjects PublicRead = new("public-read");

    public static readonly CannedAclForObjects PublicReadWrite = new("public-read-write");

    public static readonly CannedAclForObjects AuthenticatedRead = new("authenticated-read");

    public static readonly CannedAclForObjects AwsExecRead = new("aws-exec-read");

    public static readonly CannedAclForObjects BucketOwnerRead = new("bucket-owner-read");

    public static readonly CannedAclForObjects BucketOwnerFullControl = new("bucket-owner-full-control");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onPrivate,
        Func<TResult> onPublicRead,
        Func<TResult> onPublicReadWrite,
        Func<TResult> onAuthenticatedRead,
        Func<TResult> onAwsExecRead,
        Func<TResult> onBucketOwnerRead,
        Func<TResult> onBucketOwnerFullControl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Private => onPrivate(),
            _ when this == PublicRead => onPublicRead(),
            _ when this == PublicReadWrite => onPublicReadWrite(),
            _ when this == AuthenticatedRead => onAuthenticatedRead(),
            _ when this == AwsExecRead => onAwsExecRead(),
            _ when this == BucketOwnerRead => onBucketOwnerRead(),
            _ when this == BucketOwnerFullControl => onBucketOwnerFullControl(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onPrivate,
        Action onPublicRead,
        Action onPublicReadWrite,
        Action onAuthenticatedRead,
        Action onAwsExecRead,
        Action onBucketOwnerRead,
        Action onBucketOwnerFullControl,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Private) onPrivate();
        else if (this == PublicRead) onPublicRead();
        else if (this == PublicReadWrite) onPublicReadWrite();
        else if (this == AuthenticatedRead) onAuthenticatedRead();
        else if (this == AwsExecRead) onAwsExecRead();
        else if (this == BucketOwnerRead) onBucketOwnerRead();
        else if (this == BucketOwnerFullControl) onBucketOwnerFullControl();
        else otherwise(Value);
    }
}
