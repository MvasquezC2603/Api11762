using Api11792.Services;
var builder = WebApplication.CreateBuilder(args);

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Nuestro servicio para generar alias
builder.Services.AddSingleton<Alias11792Service>();

var app = builder.Build();

// Swagger en Dev
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// OJO: No forzamos HTTPS para que Postman/CURL usen http sin error
// app.UseHttpsRedirection();

app.MapControllers();
app.Run();
