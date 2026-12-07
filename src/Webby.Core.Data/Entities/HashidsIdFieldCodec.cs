using HashidsNet;
using Webby.Core.Contract.Settings;

namespace Webby.Core.Data.Entities
{
    /// <summary>
    /// Hashids-based <see cref="IIdFieldCodec"/>: obfuscates sequential ids behind a short,
    /// URL-safe, alphanumeric string. Reversible by anyone who knows the salt, so this hides
    /// id sequence/volume rather than providing real cryptographic secrecy.
    /// </summary>
    public sealed class HashidsIdFieldCodec : IIdFieldCodec
    {
        public const string SaltSettingKey = "IdField:Salt";
        private const string DefaultSalt = "webby-idfield-default-salt-change-me";
        private const int MinHashLength = 10;

        private readonly Hashids _hashids;

        public HashidsIdFieldCodec(ISettingsAccessor settings)
        {
            var salt = settings.Get(SaltSettingKey, DefaultSalt);
            _hashids = new Hashids(salt, MinHashLength);
        }

        public string Encode(int value) => _hashids.Encode(value);

        public int Decode(string encoded)
        {
            var decoded = _hashids.Decode(encoded);
            if (decoded.Length == 0)
                throw new FormatException($"'{encoded}' is not a valid encoded {nameof(IdField)}.");

            return decoded[0];
        }

        public int? TryDecode(string encoded)
        {
            try
            {
                var decoded = _hashids.Decode(encoded);
                return decoded.Length > 0 ? decoded[0] : null;
            }
            catch
            {
                return null;
            }
        }
    }
}
