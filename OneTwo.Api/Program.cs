using OneTwo.Api.EndPoints;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddValidation();
var app = builder.Build();
app.MapPlayersEndPoints();
app.Run();