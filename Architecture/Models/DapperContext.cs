using System.Data;
using Npgsql;

namespace Architecture.Models
{
    public class DapperContext
    {
        private readonly IConfiguration config;
        public DapperContext(IConfiguration config)
        {
            this.config = config;
        }
        public IDbConnection Connection()
        {
            return new NpgsqlConnection(config.GetConnectionString("con"));
        }
    }
}
