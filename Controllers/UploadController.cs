using Microsoft.AspNetCore.Mvc;
using DynamicDataMappingDemo.Models;
using DynamicDataMappingDemo.Data;
using CsvHelper;
using System.Globalization;

namespace DynamicDataMappingDemo.Controllers
{
    public class UploadController : Controller
    {
        private readonly IWebHostEnvironment _env;

        public UploadController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        public async Task<IActionResult> Index(UploadViewModel model)
        {
            if (model.CsvFile == null || string.IsNullOrEmpty(model.TableName))
                return View(model);

            var filePath = Path.Combine(_env.WebRootPath, "uploads", model.CsvFile.FileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.CsvFile.CopyToAsync(stream);
            }

            var previewData = new List<Dictionary<string, string>>();
            using (var reader = new StreamReader(filePath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                var records = csv.GetRecords<dynamic>().Take(10);
                foreach (var record in records)
                {
                    var dict = new Dictionary<string, string>();
                    foreach (var kv in record)
                        dict[kv.Key] = kv.Value;
                    previewData.Add(dict);
                }
            }

            TempData["TableName"] = model.TableName;
            TempData["FilePath"] = filePath;
            return View("Preview", previewData);
        }

        [HttpPost]
        public IActionResult LoadToSql(List<ColumnMetadata> columns)
        {
            var tableName = TempData["TableName"]?.ToString();
            var filePath = TempData["FilePath"]?.ToString();

            if (string.IsNullOrEmpty(tableName) || string.IsNullOrEmpty(filePath))
                return RedirectToAction("Index");

            var loader = new SqlLoader();
            var result = loader.LoadCsvToSql(filePath, tableName, columns);

            ViewBag.Message = result ? "Data loaded successfully!" : "Failed to load data.";
            return View("Index");
        }
    }
}