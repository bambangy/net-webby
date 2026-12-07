using System.Reflection;

namespace Webby.Core.Shared
{
    public abstract class SmartEnum<T> : IEquatable<SmartEnum<T>>
    where T : SmartEnum<T>
    {
        public string Value { get; }

        protected SmartEnum(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("SmartEnum value must not be empty.", nameof(value));

            Value = value;
        }

        public static IReadOnlyList<T> All => SmartEnumRegistry<T>.All;

        public static T FromValue(string value) =>
            SmartEnumRegistry<T>.FromValue(value)
            ?? throw new ArgumentException($"No {typeof(T).Name} with value '{value}'.", nameof(value));

        public static T? FromValueOrDefault(string value) =>
            SmartEnumRegistry<T>.FromValue(value);

        public static bool TryParse(string? value, IFormatProvider? provider, out T result)
        {
            if (!string.IsNullOrWhiteSpace(value) && SmartEnumRegistry<T>.FromValue(value) is { } found)
            {
                result = found;
                return true;
            }

            result = null!;
            return false;
        }

        public bool Equals(SmartEnum<T>? other) =>
            other is not null && string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);

        public override bool Equals(object? obj) => obj is SmartEnum<T> other && Equals(other);
        public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Value);
        public override string ToString() => Value;

        public static bool operator ==(SmartEnum<T>? a, SmartEnum<T>? b) =>
            a is null ? b is null : a.Equals(b);

        public static bool operator !=(SmartEnum<T>? a, SmartEnum<T>? b) => !(a == b);

        public static implicit operator string(SmartEnum<T> e) => e.Value;
    }

    internal static class SmartEnumRegistry<T> where T : SmartEnum<T>
    {
        private static readonly Lazy<IReadOnlyList<T>> _all = new(Discover);
        private static readonly Lazy<Dictionary<string, T>> _byValue = new(() =>
            _all.Value.ToDictionary(e => e.Value, StringComparer.OrdinalIgnoreCase));

        public static IReadOnlyList<T> All => _all.Value;
        public static T? FromValue(string value) => _byValue.Value.GetValueOrDefault(value);

        private static IReadOnlyList<T> Discover()
        {
            var type = typeof(T);
            var members = type
                .GetFields(BindingFlags.Public | BindingFlags.Static)
                .Where(f => type.IsAssignableFrom(f.FieldType))
                .Select(f => (T)f.GetValue(null)!)
                .Concat(
                    type.GetProperties(BindingFlags.Public | BindingFlags.Static)
                        .Where(p => type.IsAssignableFrom(p.PropertyType))
                        .Select(p => (T)p.GetValue(null)!))
                .Where(v => v is not null)
                .ToList();

            return members.AsReadOnly();
        }
    }
}
