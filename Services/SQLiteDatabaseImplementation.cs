using _1DV027_API_Design.Core.Database;
using SQLite;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace _1DV027_API_Design.Services
{
    public class SQLiteDatabaseImplementation : IDatabaseConnection
    {
        private const string DB_NAME = "1dv027apidesign.db3";
        private readonly string dbPath;
        private readonly SQLiteAsyncConnection connection;

        public SQLiteDatabaseImplementation()
        {
            dbPath = Path.Combine([Directory.GetCurrentDirectory(), "Database", DB_NAME]);

            // If the database file doesn't exist we run the seed script.
            bool runSeedInsert = !File.Exists(dbPath);

            connection = new SQLiteAsyncConnection(dbPath);

            Task task = Task.Run(async () => {
                await DatabaseSetup();
                if (runSeedInsert)
                {
                    try
                    {
                        await RunSeedScript();
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex);
                        return;
                    }
                }
            });

            // Safety net for Unobserved Exception. Some inserts from SQLite might bubble out and be treated as Unobserved,
            // this is with two catches sorounding it?
            task.ContinueWith(t =>
            {
                if (t.Exception != null)
                {
                    Debug.WriteLine($"Unobserved Exception: {t.Exception}");
                }
            }, TaskContinuationOptions.OnlyOnFaulted);
        }

        private async Task DatabaseSetup()
        {
            // Manually enable foreign keys.
            await connection.ExecuteAsync("PRAGMA foreign_keys = ON;");

            // We have to separately create each table, because joint executes doesn't work???
            await connection.ExecuteAsync(@"
            CREATE TABLE IF NOT EXISTS movies (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                title VARCHAR(255) NOT NULL,
                description TEXT,
                release_date INTEGER NOT NULL,
                genres json_array NOT NULL
            );");

            await connection.ExecuteAsync(@"
            CREATE TABLE IF NOT EXISTS ratings (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                movie_id INTEGER NOT NULL,
                rating DECIMAL(2, 1) NOT NULL,
                FOREIGN KEY (movie_id) REFERENCES movies(id) ON DELETE CASCADE
            );");

            await connection.ExecuteAsync(@"
            CREATE TABLE IF NOT EXISTS actors (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name VARCHAR(255) NOT NULL
            );");

            await connection.ExecuteAsync(@"
            CREATE TABLE IF NOT EXISTS actor_movies (
	            id INTEGER PRIMARY KEY AUTOINCREMENT,
	            movie_id INTEGER NOT NULL,
                actor_id INTEGER NOT NULL,
                FOREIGN KEY (movie_id) REFERENCES movies(id) ON DELETE CASCADE,
                FOREIGN KEY (actor_id) REFERENCES actors(id) ON DELETE CASCADE
            );");

            await connection.ExecuteAsync(@"
            CREATE TABLE IF NOT EXISTS users (
	            id INTEGER PRIMARY KEY AUTOINCREMENT,
                name VARCHAR(255) NOT NULL UNIQUE,
                password VARCHAR(255) NOT NULL
            );");
        }

        private async Task RunSeedScript()
        {
            Debug.WriteLine("No database found running seed script... This may take a while.");

            using (StreamReader reader = new StreamReader(Path.Combine([Directory.GetCurrentDirectory(), "Dataset", "seed.data"])))
            {
                string? line;
                int index = 0;
                string table = string.Empty;
                string query = string.Empty;
                int expectedArgs = 0;
                bool shouldConcat = false;
                string buffer = string.Empty;

                while ((line = reader.ReadLine()) is not null)
                {
                    try
                    {
                        if (Regex.IsMatch(line, @"^--[a-z_]+"))
                        {
                            // cut "--"
                            table = line.Substring(2);

                            switch (table)
                            {
                                case "movies":
                                    query = "(id, title, description, release_date, genres) VALUES (?, ?, ?, ?, ?)";
                                    expectedArgs = 5;
                                    break;
                                case "ratings":
                                    query = "(movie_id, rating) VALUES (?, ?)";
                                    expectedArgs = 2;
                                    break;
                                case "actors":
                                    query = "(id, name) VALUES (?, ?)";
                                    expectedArgs = 2;
                                    break;
                                case "actor_movies":
                                    query = "(movie_id, actor_id) VALUES (?, ?)";
                                    expectedArgs = 2;
                                    break;
                                default:
                                    break;
                            }
                            continue;
                        }

                        if (shouldConcat)
                        {
                            shouldConcat = false;
                            line = buffer + line;
                            buffer = string.Empty;
                        }

                        object[] args = line.Split("||");

                        // When writing the parsed data it sometimes introduces a line break.
                        // To account for this we need to basically concat with the next line.
                        if (args.Length < expectedArgs)
                        {
                            buffer = line;
                            shouldConcat = true;
                            continue;
                        }

                        await connection.ExecuteAsync($"INSERT INTO {table} {query}", args);
                        index++;
                    }
                    catch (SQLiteException e)
                    {
                        Debug.WriteLine($"Error: There was an error parsing {line} :: The message is: {e.Message} :: At line {index}");
                    }
                }
            }
        }

        public async Task<bool> ReCreateTables()
        {
            await connection.ExecuteAsync("BEGIN TRANSACTION;");

            try
            {
                await connection.ExecuteAsync("DROP TABLE IF EXISTS movies;");
                await connection.ExecuteAsync("DROP TABLE IF EXISTS genres;");
                await connection.ExecuteAsync("DROP TABLE IF EXISTS movie_genres;");
                await connection.ExecuteAsync("DROP TABLE IF EXISTS ratings;");
                await connection.ExecuteAsync("DROP TABLE IF EXISTS actors;");
                await connection.ExecuteAsync("DROP TABLE IF EXISTS actor_movies;");
                await connection.ExecuteAsync("DROP TABLE IF EXISTS actor_movies;");

                await DatabaseSetup();

                await connection.ExecuteAsync("COMMIT;");
                return true;
            }
            catch (SQLiteException)
            {
                await connection.ExecuteAsync("ROLLBACK;");
                return false;
            }
        }

        public async Task Delete<T>(T entity) where T : DatabaseEntity, new()
        {
            await connection.DeleteAsync(entity);
        }

        public async Task<T[]> GetEntities<T>(Query[]? queries = null) where T : DatabaseEntity, new()
        {
            if (queries is null)
            {
                return await connection.Table<T>().ToArrayAsync();
            }

            if (DatabaseEntity.TryGetTableName<T>(out string table))
            {
                string query = $"SELECT * FROM {table}";
                List<object> args = new();

                for (int i = 0; i < queries.Length; i++)
                {
                    query += i == 0 ? " WHERE" : " AND";
                    query += $" {queries[i].Column} LIKE ?";

                    args.Add($"%{queries[i].Value}%");
                }

                return (await connection.QueryAsync<T>(query, [.. args])).ToArray();
            }

            return []; // Return empty if nothing else.
        }

        public async Task<T[]> GetEntities<T>(int page, int perPage, Query[]? queries = null) where T : DatabaseEntity, new()
        {
            if (DatabaseEntity.TryGetTableName<T>(out string table))
            {
                string query = $"SELECT * FROM {table}";
                List<object> args = new();

                if (queries is not null)
                {
                    for (int i = 0; i < queries.Length; i++)
                    {
                        query += i == 0 ? " WHERE" : " AND";
                        query += $" {queries[i].Column} LIKE ?";

                        args.Add($"%{queries[i].Value}%");
                    }
                }

                int offset = (page - 1) * perPage;

                args.Add(perPage);
                args.Add(offset);

                return (await connection.QueryAsync<T>($"{query} LIMIT ? OFFSET ?", [.. args])).ToArray();
            }
            else
            {
                return [];
            }
        }

        public async Task<T?> GetEntityById<T>(int id) where T : DatabaseEntity, new()
        {
            return await connection.Table<T>().Where(x => x.EntityId == id).FirstOrDefaultAsync();
        }

        public async Task Update<T>(T entity) where T : DatabaseEntity, new()
        {
            await connection.UpdateAsync(entity);
        }

        public async Task Create<T>(T entity) where T : DatabaseEntity, new()
        {
            await connection.InsertAsync(entity);
        }

        public async Task<TEntity?> GetEntityWhereColumnEquals<TEntity, TType>(string columnName, TType value) 
            where TEntity : DatabaseEntity, new()
        {
            // First check if column exist, this is to ensure that that the query is based on the strict model implementation.
            // Sort of security check against unwanted executions.
            if (DatabaseEntity.HasColumnOfNameAndType<TEntity>(columnName, typeof(TType))
                && DatabaseEntity.TryGetTableName<TEntity>(out string tName))
            {
                return (await connection.QueryAsync<TEntity>($"SELECT * FROM {tName} WHERE {columnName} = ?",
                [
                    value
                ])).FirstOrDefault();
            }
            else
            {
                return null;
            }
        }

        public async Task<List<TDependant>> GetEntitiesFromIdOf<TNavigator, TDependant>(string foreignKey, TNavigator navigator)
            where TNavigator : DatabaseEntity, new()
            where TDependant : DatabaseEntity, new()
        {
            if (DatabaseEntity.TryGetTableName<TDependant>(out string table))
            {
                return await connection.QueryAsync<TDependant>($"SELECT * FROM {table} WHERE {foreignKey} = ?", [
                    navigator.EntityId
                ]);
            }
            else
            {
                return [];
            }
        }
    }
}
