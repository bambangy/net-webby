namespace Webby.Core.Data.Entities
{
    /// <summary>
    /// An entity identifier backed by a plain <see cref="int"/> in the database, but rendered/parsed
    /// as an opaque encoded string (e.g. "k3F9pLq2") at every boundary that leaves the app — API
    /// responses, view models, URLs — via <see cref="Codec"/>.
    /// </summary>
    public readonly struct IdField : IEquatable<IdField>, IComparable<IdField>
    {
        /// <summary>
        /// The encoder used by <see cref="ToString"/>/<see cref="Parse"/>. Set once at startup
        /// (<c>IdField.Codec = app.Services.GetRequiredService&lt;IIdFieldCodec&gt;();</c>) — an
        /// ambient dependency, same shape as <see cref="System.Globalization.CultureInfo.CurrentCulture"/>,
        /// so the struct can format itself without threading DI through every call site.
        /// </summary>
        public static IIdFieldCodec? Codec { get; set; }

        public int Value { get; }

        public IdField(int value)
        {
            Value = value;
        }

        public static implicit operator IdField(int value) => new(value);

        public static implicit operator int(IdField id) => id.Value;

        /// <summary>Parses a previously-encoded id string back into its raw value.</summary>
        public static IdField Parse(string encoded)
        {
            if (Codec is null)
                throw new InvalidOperationException($"{nameof(IdField)}.{nameof(Codec)} has not been configured.");

            return new IdField(Codec.Decode(encoded));
        }

        public static bool TryParse(string? encoded, out IdField id)
        {
            id = default;
            if (string.IsNullOrEmpty(encoded) || Codec is null)
                return false;

            var value = Codec.TryDecode(encoded);
            if (value is null)
                return false;

            id = new IdField(value.Value);
            return true;
        }

        /// <summary>The opaque, encoded form — what gets displayed/serialized.</summary>
        public override string ToString()
            => Codec is null ? Value.ToString() : Codec.Encode(Value);

        public bool Equals(IdField other) => Value == other.Value;

        public override bool Equals(object? obj) => obj is IdField other && Equals(other);

        public override int GetHashCode() => Value.GetHashCode();

        public int CompareTo(IdField other) => Value.CompareTo(other.Value);

        public static bool operator ==(IdField left, IdField right) => left.Equals(right);

        public static bool operator !=(IdField left, IdField right) => !left.Equals(right);
    }
}
