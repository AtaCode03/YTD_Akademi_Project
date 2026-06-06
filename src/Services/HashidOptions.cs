namespace YTDAkademi.Services
{
    public sealed class HashidOptions
    {
        public const string SectionName = "Hashids";

        public string Salt { get; set; } = "YTDAkademi-RouteIds-v1";
        public int MinHashLength { get; set; } = 6;
    }
}
