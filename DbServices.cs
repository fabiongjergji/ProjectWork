using System.Data;
using Microsoft.Data.SqlClient;

namespace PizzeriaIAL
{
    public class DbServices
    {
        private IConfiguration _cfg;
        private SqlConnection _connection;

        public DbServices(IConfiguration cfg)
        {
            _cfg = cfg;
        }

        private async Task Create()
        {
            string connString = _cfg.GetConnectionString("Database")
                ?? throw new InvalidOperationException("Connection string 'Database' not found.");

            _connection = new SqlConnection(connString);
            await _connection.OpenAsync();
        }

        public async Task<IDbConnection> GetConnection()
        {
            if (_connection == null)
            {
                await Create();
            }

            return _connection;
        }

        public async ValueTask DisposeAsync()
        {
            await _connection.OpenAsync();
        }
    }
}