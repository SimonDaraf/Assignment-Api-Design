using SQLite;

namespace _1DV027_API_Design.Core.Database
{
    [Table("users")]
    public class Users : DatabaseEntity
    {
        [PrimaryKey]
        [AutoIncrement]
        [Column("id")]
        public override int EntityId { get; set; }

        [NotNull]
        [Unique]
        [Column("name")]
        public string Name { get; set; }

        [NotNull]
        [Column("password")]
        public string Password { get; set; }
    }
}
