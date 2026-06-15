using SQLite;
using System.Reflection;

namespace _1DV027_API_Design.Core.Database
{
    [Table("ratings")]
    public class Ratings : DatabaseEntity
    {
        [PrimaryKey]
        [AutoIncrement]
        [Column("id")]
        public override int EntityId { get; set; }

        [NotNull]
        [Indexed]
        [Column("movie_id")]
        public int MovieId { get; set; }

        [Column("rating")]
        public float Rating { get; set; }
    }
}
