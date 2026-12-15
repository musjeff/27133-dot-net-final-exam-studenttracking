using MySqlConnector;

namespace StudentTrackWeb.Data;

public class UserRepository
{
    private readonly Db _db;
    public UserRepository(Db db) => _db = db;

    public bool UsernameExists(string username)
    {
        using var conn = _db.Open();
        using var cmd = new MySqlCommand("SELECT COUNT(*) FROM Users WHERE Username=@u", conn);
        cmd.Parameters.AddWithValue("@u", username);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public int Insert(string username, string passwordHash)
    {
        using var conn = _db.Open();
        using var cmd = new MySqlCommand(
            "INSERT INTO Users(Username,Password) VALUES(@u,@p)", conn);
        cmd.Parameters.AddWithValue("@u", username);
        cmd.Parameters.AddWithValue("@p", passwordHash);
        cmd.ExecuteNonQuery();
        return (int)cmd.LastInsertedId;
    }

    // Returns null when the username does not exist
    public (int UserId, string PasswordHash)? GetByUsername(string username)
    {
        using var conn = _db.Open();
        using var cmd = new MySqlCommand(
            "SELECT UserId, Password FROM Users WHERE Username=@u", conn);
        cmd.Parameters.AddWithValue("@u", username);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        return (r.GetInt32(0), r.GetString(1));
    }
}