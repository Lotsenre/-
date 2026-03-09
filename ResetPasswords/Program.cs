using Npgsql;

var connStr = "Host=localhost;Port=5432;Database=logiflow;Username=postgres;Password=root";
await using var conn = new NpgsqlConnection(connStr);
await conn.OpenAsync();

var users = new[] { "admin", "logist1", "logist2", "warehouse1", "warehouse2" };

foreach (var login in users)
{
    var hash = BCrypt.Net.BCrypt.HashPassword(login);
    await using var cmd = new NpgsqlCommand("UPDATE users SET password_hash = @hash WHERE login = @login", conn);
    cmd.Parameters.AddWithValue("login", login);
    cmd.Parameters.AddWithValue("hash", hash);
    var rows = await cmd.ExecuteNonQueryAsync();
    Console.WriteLine($"{login} -> updated ({rows} row)");
}

Console.WriteLine("Done! Passwords reset to match logins.");
