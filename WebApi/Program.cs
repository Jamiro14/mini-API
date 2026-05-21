using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/check", () =>
{
    try
    {
        var client = new MongoClient("mongodb://gbs:geheim@localhost:27017");

        var databases = client.ListDatabaseNames().ToList();

        return Results.Ok(new
        {
            message = "Zugriff auf MongoDB ok",
            databases
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(ex.Message);
    }
});

app.Run();