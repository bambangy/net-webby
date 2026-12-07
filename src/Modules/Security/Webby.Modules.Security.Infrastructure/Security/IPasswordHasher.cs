namespace Webby.Modules.Security.Infrastructure.Security
{
    public interface IPasswordHasher
    {
        (byte[] Hash, byte[] Salt) HashPassword(string password);

        bool VerifyPassword(string password, byte[] hash, byte[] salt);
    }
}
