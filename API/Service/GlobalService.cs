

using Api.Dtos;
using API.Dal.Context;
using API.Dal.Context.Interface;
using API.Helper.Config;
using API.Helper.Const;
using Microsoft.Extensions.Options;
using System.Dynamic;
using ILogger = Serilog.ILogger;

namespace API.Service
{

    public class GlobalService
    {
        private readonly CpaContext _context;
        private readonly AppSettingsSecret _configSecret;
        private readonly ILogger _logger;
        private readonly IDapperBaseRepository _con;

        public GlobalService(
        CpaContext context,
        IDapperBaseRepository dapper,
        IOptionsMonitor<AppSettingsSecret> configSecret,
        ILogger logger)
        {
            _configSecret = configSecret.CurrentValue;
            _logger = logger;
            _con = dapper;
            _context = context;
        }


        public List<CodeTableRes> GetTTable(string table)
        {
            var query = $"SELECT {table}Id AS Value, {table}Desc AS Label FROM T_{table}";
            return _con.Query<CodeTableRes>(query).ToList();
        }


        public string? GetLastUpdateTTable()
        {
            return _context.ConfGloblaParamters.Where(x => x.GlobalParameter == ConfGlobalParameter.LastChangeTTable).FirstOrDefault()?.GlobalParameterValue;
            //return null;
        }

        public dynamic GetAllTTable()
        {
            var x = new ExpandoObject() as IDictionary<string, Object>;

            var queryGetAllT = @"SELECT RIGHT(TABLE_NAME, LEN(TABLE_NAME) - 2) 
                                 FROM INFORMATION_SCHEMA.TABLES
                                 WHERE TABLE_NAME LIKE 'T_%' AND TABLE_NAME NOT LIKE 'TEMP%'";

            List<string> allTTable = _con.Query<string>(queryGetAllT).ToList();

            foreach (string item in allTTable)
            {
                //var fixTableName = item.Substring(0, 1).ToLower() + item.Substring(1);

                //var query = $"SELECT {item}Id AS Value, {item}Desc AS Label FROM T_{item}";
                //var list = _con.Query<CodeTableRes>(query).ToList();
                //x.Add(fixTableName, list);

                var fixTableName = item.Substring(0, 1).ToLower() + item.Substring(1);

                // Get column names for the current table
                var columnQuery = $"SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'T_{item}'";
                var columns = _con.Query<string>(columnQuery).ToList();

                // Define mapping of columns to Value and Label
                var valueColumn = $"{item}Id";
                var labelColumn = $"{item}Desc";

                // Check if 'Color' column exists in the table
                var hasColorColumn = columns.Contains("Color");

                // Construct the select query dynamically with mapped columns
                var columnsStr = $"{valueColumn} AS Value, {labelColumn} AS Label";
                if (hasColorColumn)
                {
                    columnsStr += ", Color"; // Add 'Color' column if it exists
                }

                var query = $"SELECT {columnsStr} FROM T_{item}";

                // Execute the query and add the results to your collection
                var list = _con.Query<CodeTableRes>(query).ToList();
                x.Add(fixTableName, list);
            }

            return x;
        }
    }
}
