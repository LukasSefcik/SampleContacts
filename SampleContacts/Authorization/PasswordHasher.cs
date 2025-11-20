using System.Text;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace SampleContacts.Authorization;

internal class PasswordHasher(string salt)
{
    public string EncryptPassword(string password)
    {
        byte[] salt1 = Encoding.ASCII.GetBytes(salt);

        return Convert.ToBase64String(KeyDerivation.Pbkdf2(
            password: password,
            salt: salt1,
            prf: KeyDerivationPrf.HMACSHA1,
            iterationCount: 11122,
            numBytesRequested: 256 / 8));
    }
}