# Dynamic Data Mapping Demo (.NET 8)

This ASP.NET MVC project allows users to upload a CSV file, preview its contents, define column metadata, and dynamically load the data into a SQL Server table.

## Features
- CSV upload with target table name
- Data preview (first 10 rows)
- Column type selection and NULL handling
- Dynamic table creation and data insertion

## Tech Stack
- ASP.NET MVC (.NET 8)
- SQL Server (LocalDB)
- CsvHelper
- Bootstrap

## Setup
1. Clone the repo
2. Update connection string in `SqlLoader.cs`
3. Run the project in Visual Studio
4. Upload a CSV and map columns

## License
MIT