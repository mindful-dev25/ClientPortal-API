using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Primitives;
using System.Data;
using System.Text;
using static ClientPortal_API.DTOs.v1.Grid.GridDTO;

namespace ClientPortal_API.Utility.v1
{
	public static class DbUtility
	{
		public static string getStringFromDataTable(DataTable dt)
		{
            StringBuilder builder = new StringBuilder();

            foreach (DataRow row in dt.Rows)
            {
                builder.Append(row[0].ToString());
            }

            return builder.ToString();
        }

        public static void AddIntParameter(List<SqlParameter> parameters, string parameterName, int? value)
        {
            if (!value.HasValue)
                return;

            parameters.Add(new SqlParameter(parameterName, SqlDbType.Int)
            {
                Value = value.Value
            });
        }

        public static void AddDecimalParameter(List<SqlParameter> parameters, string parameterName, decimal? value)
        {
            if (!value.HasValue)
                return;

            parameters.Add(new SqlParameter(parameterName, SqlDbType.Decimal)
            {
                Value = value.Value
            });
        }

        public static void AddBoolParameter(List<SqlParameter> parameters, string parameterName, bool? value)
        {
            if (!value.HasValue)
                return;

            parameters.Add(new SqlParameter(parameterName, SqlDbType.Bit)
            {
                Value = value.Value
            });
        }

        public static void AddDateParameter(List<SqlParameter> parameters, string parameterName, DateTime? value)
        {
            if (!value.HasValue)
                return;

            parameters.Add(new SqlParameter(parameterName, SqlDbType.Date)
            {
                Value = value.Value
            });

        }

        public static void AddStringParameter(List<SqlParameter> parameters, string parameterName, int size, string? value)
        {
            if (string.IsNullOrEmpty(value))
                return;

            parameters.Add(new SqlParameter(parameterName, SqlDbType.VarChar, size)
            {
                Value = value
            });

        }
        public static void AddStringParameter(List<SqlParameter> parameters, string parameterName, string? value)
        {
            AddStringParameter(parameters, parameterName, 50, value);
        }

        public static void AddGridParameters(List<SqlParameter> parameters, GridSearchParameters searchParameters)
        {
            AddIntParameter(parameters, "@page_number", searchParameters.PageNumber);
            AddIntParameter(parameters, "@page_size", searchParameters.PageSize);
            AddStringParameter(parameters, "@sort_by", searchParameters.SortBy);
            AddStringParameter(parameters, "@sort_direction", searchParameters.SortDirection);
        }
    }
}

