using GameStore.Api.Data;
using GameStore.Api.EndPoints;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.AddGameStoreDb();
var app = builder.Build();

app.MapGameEndPoints();
app.MapGenresEndPoints();
app.MigrateDb();
app.Run();


