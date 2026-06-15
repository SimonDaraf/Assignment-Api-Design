using SQLite;

namespace _1DV027_API_Design.Core.Database
{
    [Table("actors")]
    public class Actors : DatabaseEntity
    {
        [PrimaryKey]
        [AutoIncrement]
        [Column("id")]
        public override int EntityId { get; set; }

        [NotNull]
        [Column("name")]
        public string Name { get; set; }
    }
}
