using SQLite;

namespace _1DV027_API_Design.Core.Database
{
    [Table("movies")]
    public class Movies : DatabaseEntity
    {
        [PrimaryKey]
        [AutoIncrement]
        [Column("id")]
        public override int EntityId { get; set; }

        [NotNull]
        [Unique]
        [Column("title")]
        public string Title { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [NotNull]
        [Column("release_date")]
        public long ReleaseDate { get; set; }

        [NotNull]
        [Column("genres")]
        public string Genres { get; set; }
    }
}
