using Microsoft.Data.SqlClient;
namespace project1.Data;
public class DbConnectionFactory(IConfiguration config) {
 public SqlConnection Create() => new(config.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Missing connection string"));
}
