namespace api.src.Modules.Projects.Domain.ValueObjects;

public sealed class CredentialKeyHash : IEquatable<CredentialKeyHash>
{
    private readonly byte[] bytes;

    private CredentialKeyHash(byte[] bytes) => this.bytes = bytes;

    public ReadOnlyMemory<byte> Bytes => bytes;

    public static CredentialKeyHash Create(byte[] keyHash)
    {
        ArgumentNullException.ThrowIfNull(keyHash);
        if (keyHash.Length != 32)
        {
            throw new ArgumentException("Key hash must contain 32 bytes.", nameof(keyHash));
        }

        return new CredentialKeyHash([.. keyHash]);
    }

    public bool Equals(CredentialKeyHash? other) => other is not null && bytes.AsSpan().SequenceEqual(other.bytes);

    public override bool Equals(object? obj) => obj is CredentialKeyHash other && Equals(other);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var value in bytes) hash.Add(value);
        return hash.ToHashCode();
    }
}
