namespace DynamicDataMappingDemo.Models
{
    public class UploadViewModel
    {
        public string TableName { get; set; }
        public IFormFile CsvFile { get; set; }
    }
}