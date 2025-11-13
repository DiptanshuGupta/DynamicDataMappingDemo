using System.Data.SqlClient;
using DynamicDataMappingDemo.Models;

namespace DynamicDataMappingDemo.Data
{
    public class SqlLoader
    {
        private readonly string _connectionString = "Server=localhost;Database=DynamicDB;Trusted_Connection=True;";

        public bool LoadCsvToSql(string filePath, string tableName, List<ColumnMetadata> columns)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                var createTable = $"CREATE TABLE {tableName} (";
                foreach (var col in columns)
                {
                    createTable += $"[{col.ColumnName}] {col.DataType} {(col.IsNullable ? "NULL" : "NOT NULL")},";
                }
                createTable = createTable.TrimEnd(',') + ")";
                new SqlCommand(createTable, conn).ExecuteNonQuery();

                using var reader = new StreamReader(filePath);
                var header = reader.ReadLine()?.Split(',');
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    var values = line.Split(',');
                    var insert = $"INSERT INTO {tableName} VALUES ('{string.Join("','", values)}')";
                    new SqlCommand(insert, conn).ExecuteNonQuery();
                }

                return true;
            }
            catch 
            {
                return false;
            }
        }
    }
}