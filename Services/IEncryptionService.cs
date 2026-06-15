namespace _1DV027_API_Design.Services
{
    public interface IEncryptionService
    {
        /// <summary>
        /// Hashes the input.
        /// </summary>
        public string Hash(string input);

        /// <summary>
        /// Verifies theinput against the hash.
        /// </summary>
        public bool VerifyHash(string input, string hash);
    }
}
