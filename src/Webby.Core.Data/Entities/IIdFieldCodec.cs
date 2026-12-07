namespace Webby.Core.Data.Entities
{
    /// <summary>Reversibly encodes/decodes the raw int behind an <see cref="IdField"/>.</summary>
    public interface IIdFieldCodec
    {
        string Encode(int value);

        /// <exception cref="FormatException">The string was not produced by this codec.</exception>
        int Decode(string encoded);

        int? TryDecode(string encoded);
    }
}
