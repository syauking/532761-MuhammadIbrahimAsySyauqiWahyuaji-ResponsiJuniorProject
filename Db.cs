using Npgsql;

namespace PayrollApp;

static class Db
{
    // The password is read from an environment variable so it is never pushed to GitHub.
    // Set it once in a terminal:  setx PAYROLL_DB_PASSWORD "your_postgres_password"
    // (then restart Visual Studio / the terminal). If it is not set, the placeholder is used.
    private static string ConnectionString =>
        "Host=localhost;Port=5432;Database=payroll_db;Username=postgres;Password=" +
        (Environment.GetEnvironmentVariable("PAYROLL_DB_PASSWORD") ?? "YOUR_PASSWORD");

    public static NpgsqlConnection Open()
    {
        var conn = new NpgsqlConnection(ConnectionString);
        conn.Open();
        return conn;
    }
}
