using HashidsNet;
using Microsoft.Extensions.Options;

namespace YTDAkademi.Services
{
    public sealed class HashidService : IHashidService
    {
        private readonly Hashids _hashids;

        public HashidService(IOptions<HashidOptions> options)
        {
            var value = options.Value;
            var minHashLength = value.MinHashLength > 0 ? value.MinHashLength : 6;
            _hashids = new Hashids(value.Salt, minHashLength);
        }

        public string Encode(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(id), "Id must be positive.");
            }

            return _hashids.Encode(id);
        }

        public bool TryDecode(string? hashid, out int id)
        {
            id = 0;
            if (string.IsNullOrWhiteSpace(hashid))
            {
                return false;
            }

            var decoded = _hashids.Decode(hashid.Trim());
            if (decoded.Length != 1 || decoded[0] <= 0)
            {
                return false;
            }

            id = decoded[0];
            return true;
        }
    }
}
