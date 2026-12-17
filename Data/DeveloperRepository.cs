using System.Data;
using Npgsql;
using PayrollApp.Models;

namespace PayrollApp.Data;

// All database access (CRUD) lives here; the form only calls these methods.
public static class DeveloperRepository
{
    // READ
    public static DataTable GetAll()
    {
        using var conn = Db.Open();
        using var adapter = new NpgsqlDataAdapter("SELECT * FROM team_performance_list", conn);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    // CREATE (INSERT)
    public static void Insert(Developer dev, string projectName)
    {
        using var conn = Db.Open();
        using var cmd = new NpgsqlCommand(
            "CALL insert_developer(@name, @project, @status, @features, @bugs)", conn);
        cmd.Parameters.AddWithValue("name", dev.Name);
        cmd.Parameters.AddWithValue("project", projectName);
        cmd.Parameters.AddWithValue("status", dev.ContractStatus);
        cmd.Parameters.AddWithValue("features", dev.FeaturesCompleted);
        cmd.Parameters.AddWithValue("bugs", dev.BugCount);
        cmd.ExecuteNonQuery();
    }

    // UPDATE
    public static void Update(Developer dev, string projectName)
    {
        using var conn = Db.Open();
        using var cmd = new NpgsqlCommand(
            "CALL update_developer(@id, @name, @project, @status, @features, @bugs)", conn);
        cmd.Parameters.AddWithValue("id", dev.Id);
        cmd.Parameters.AddWithValue("name", dev.Name);
        cmd.Parameters.AddWithValue("project", projectName);
        cmd.Parameters.AddWithValue("status", dev.ContractStatus);
        cmd.Parameters.AddWithValue("features", dev.FeaturesCompleted);
        cmd.Parameters.AddWithValue("bugs", dev.BugCount);
        cmd.ExecuteNonQuery();
    }

    // DELETE
    public static void Delete(int idDev)
    {
        using var conn = Db.Open();
        using var cmd = new NpgsqlCommand("CALL delete_developer(@id)", conn);
        cmd.Parameters.AddWithValue("id", idDev);
        cmd.ExecuteNonQuery();
    }
}
