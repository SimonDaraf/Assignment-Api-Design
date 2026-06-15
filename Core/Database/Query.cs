namespace _1DV027_API_Design.Core.Database
{
    public struct Query
    {
        public string Column { get; set; }
        public string Value { get; set; }

        public Query(string column, string value)
        {
            Column = column;
            Value = value;
        }
    }
}
