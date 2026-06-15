using SQLite;
using System.Reflection;

namespace _1DV027_API_Design.Core.Database
{
    /// <summary>
    /// Represents a general database entity.
    /// </summary>
    public abstract class DatabaseEntity
    {
        public virtual int EntityId { get; set; }

        /// <summary>
        /// Checks if the database entity of specified type contain a column of given name.
        /// </summary>
        public static bool HasColumnOfNameAndType<T>(string name, Type type) where T : DatabaseEntity
        {
            // Access property metadata of class of given type.
            PropertyInfo[] properties = typeof(T).GetProperties();

            foreach (PropertyInfo property in properties)
            {
                // Access any attribute metadata associated with given property.
                ColumnAttribute? attr = property.GetCustomAttribute<ColumnAttribute>();

                if (attr != null && attr.Name.Equals(name) && property.PropertyType == type)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Tries to access the table name of specified type.
        /// </summary>
        public static bool TryGetTableName<T>(out string name) where T : DatabaseEntity
        {
            try
            {
                // Try to extract the table attribute from class metadata.
                TableAttribute[] tableAttributes = typeof(T).GetCustomAttributes<TableAttribute>().ToArray();

                foreach (TableAttribute table in tableAttributes)
                {
                    if (table != null)
                    {
                        name = table.Name;
                        return true;
                    }
                }

                name = string.Empty;
                return false;
            }
            catch (Exception)
            {
                name = string.Empty;
                return false;
            }
        }
    }
}
