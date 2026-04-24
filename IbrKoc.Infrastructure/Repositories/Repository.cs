using Dapper;
using IbrKoc.Domain;
using Microsoft.Data.SqlClient;
using System.Data;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
using static System.Net.Mime.MediaTypeNames;

namespace IbrKoc.Infrastructure.Repositories
{
    public class Repository
    {
        private readonly string _connectionString = "Data Source=10.128.4.7;Persist Security Info=True;User ID=pxltest;Password=pxltest;" +
            "Pooling=False;MultipleActiveResultSets=False;Encrypt=False;TrustServerCertificate=False;" +
            "Application Name=\"SQL Server Management Studio\";Command Timeout=0";
        public Repository() { }
        protected IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}