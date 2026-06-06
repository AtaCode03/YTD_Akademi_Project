namespace YTDAkademi.Services
{
    public interface IHashidService
    {
        string Encode(int id);

        bool TryDecode(string? hashid, out int id);
    }
}
