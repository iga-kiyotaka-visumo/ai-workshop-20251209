using MySqlConnector;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// MySQL接続文字列（ハードコーディング）
const string connectionString = "Server=db;Port=3306;Database=devdb;User=devuser;Password=devpassword;";

// テーブル作成
using (var scope = app.Services.CreateScope())
{
    try
    {
        using var connection = new MySqlConnection(connectionString);
        connection.Open();
        using var command = new MySqlCommand(@"
            CREATE TABLE IF NOT EXISTS Todos (
                Id INT AUTO_INCREMENT PRIMARY KEY,
                Title VARCHAR(255) NOT NULL,
                Year INT NOT NULL,
                Month INT NOT NULL
            );", connection);
        command.ExecuteNonQuery();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Database initialization failed: {ex.Message}");
    }
}

// MySQL接続テスト用エンドポイント
app.MapGet("/db-test", async () =>
{
    try
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new MySqlCommand("SELECT VERSION()", connection);
        var version = await command.ExecuteScalarAsync();

        return Results.Ok(new { status = "connected", mysqlVersion = version?.ToString() });
    }
    catch (Exception ex)
    {
        return Results.Problem($"MySQL connection failed: {ex.Message}");
    }
})
.WithName("DbTest")
.WithOpenApi();

app.MapGet("/todos", async () =>
{
    var todos = new List<Todo>();
    await using var connection = new MySqlConnection(connectionString);
    await connection.OpenAsync();
    await using var command = new MySqlCommand("SELECT Id, Title, Year, Month FROM Todos", connection);
    await using var reader = await command.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        todos.Add(new Todo
        {
            Id = reader.GetInt32(0),
            Title = reader.GetString(1),
            Year = reader.GetInt32(2),
            Month = reader.GetInt32(3)
        });
    }
    return todos;
})
.WithName("GetTodos")
.WithOpenApi();

app.MapPost("/todos", async (Todo todo) =>
{
    await using var connection = new MySqlConnection(connectionString);
    await connection.OpenAsync();
    await using var command = new MySqlCommand("INSERT INTO Todos (Title, Year, Month) VALUES (@Title, @Year, @Month)", connection);
    command.Parameters.AddWithValue("@Title", todo.Title);
    command.Parameters.AddWithValue("@Year", todo.Year);
    command.Parameters.AddWithValue("@Month", todo.Month);
    await command.ExecuteNonQueryAsync();
    return Results.Created($"/todos/{command.LastInsertedId}", todo);
})
.WithName("CreateTodo")
.WithOpenApi();

app.Run();

public class Todo
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
}
