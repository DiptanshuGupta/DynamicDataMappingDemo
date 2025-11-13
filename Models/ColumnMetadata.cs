using System.ComponentModel.DataAnnotations;

namespace DynamicDataMappingDemo.Models
{
    public class ColumnMetadata
    {
        [Required]
        public string ColumnName { get; set; }

        [Required]
        public string DataType { get; set; }

        public bool IsNullable { get; set; }
    }
}