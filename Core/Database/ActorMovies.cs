using SQLite;
using System.Reflection;

namespace _1DV027_API_Design.Core.Database
{
    [Table("actor_movies")]
    public class ActorMovies : DatabaseEntity
    {
        [PrimaryKey]
        [AutoIncrement]
        [Column("id")]
        public override int EntityId { get; set; }

        [NotNull]
        [Indexed]
        [Column("actor_id")]
        public int ActorId { get; set; }

        [NotNull]
        [Indexed]
        [Column("movie_id")]
        public int MovieId { get; set; }
    }
}
