using _1DV027_API_Design.Core.Database;

namespace _1DV027_API_Design.Services
{
    /// <summary>
    /// General database interface.
    /// </summary>
    public interface IDatabaseConnection
    {
        /// <summary>
        /// Reconstructs the database.
        /// </summary>
        public Task<bool> ReCreateTables();

        /// <summary>
        /// Get all entities of given type.
        /// </summary>
        public Task<T[]> GetEntities<T>(Query[]? queries = null) where T : DatabaseEntity, new();

        /// <summary>
        /// Get all entities of given type by limited amount.
        /// </summary>
        public Task<T[]> GetEntities<T>(int page, int perPage, Query[]? queries = null) where T : DatabaseEntity, new();

        /// <summary>
        /// Retrieves a specific entity based on given id.
        /// </summary>
        public Task<T?> GetEntityById<T>(int id) where T : DatabaseEntity, new();

        /// <summary>
        /// Adds an entity to the database.
        /// </summary>
        public Task Create<T>(T entity) where T : DatabaseEntity, new();

        /// <summary>
        /// Updates an entity to the database.
        /// </summary>
        public Task Update<T>(T entity) where T : DatabaseEntity, new();

        /// <summary>
        /// Deletes specified entity from the database.
        /// </summary>
        public Task Delete<T>(T entity) where T : DatabaseEntity, new();

        /// <summary>
        /// Tries to get an entity where a column of given column anme exists with the given value.
        /// </summary>
        public Task<TEntity?> GetEntityWhereColumnEquals<TEntity, TType>(string columnName, TType value) 
            where TEntity : DatabaseEntity, new();

        /// <summary>
        /// Returns a list of all dependent database entities given they reference the given navigator database entity.
        /// </summary>
        public Task<List<TDependant>> GetEntitiesFromIdOf<TNavigator, TDependant>(string foreignKey, TNavigator navigator)
            where TNavigator : DatabaseEntity, new()
            where TDependant : DatabaseEntity, new();
    }
}
