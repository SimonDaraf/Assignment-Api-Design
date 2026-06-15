using System.Security.Cryptography;
using System.Text;

namespace _1DV027_API_Design.Services
{
    /// <summary>
    /// Direct implementation of <see href="https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.hashalgorithm.computehash?view=net-6.0#system-security-cryptography-hashalgorithm-computehash(system-byte())">this Microsoft guide.</see>
    /// </summary>
    public class EncryptionImplementation : IEncryptionService
    {
        public string Hash(string input)
        {
            // Releases resources when done.
            using SHA256 sha256 = SHA256.Create();

            byte[] data = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            StringBuilder stringBuilder = new StringBuilder();

            for (int i = 0; i < data.Length; i++)
            {
                stringBuilder.Append(data[i].ToString("x2")); // Hex format.
            }

            return stringBuilder.ToString();
        }

        public bool VerifyHash(string input, string hash)
        {
            // Releases resources when done.
            using SHA256 sha256 = SHA256.Create();

            string inputHash = Hash(input);
            StringComparer comparer = StringComparer.OrdinalIgnoreCase;
            return comparer.Compare(inputHash, hash) == 0;
        }
    }
}
