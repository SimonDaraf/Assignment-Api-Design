using _1DV027_API_Design.Services;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register services.
builder.Services.AddSingleton<IDatabaseConnection, SQLiteDatabaseImplementation>();
builder.Services.AddSingleton<IEncryptionService, EncryptionImplementation>();
builder.Services.AddSingleton<IAuthorizationService, JwtAuthorizationService>();

if (builder.Environment.IsProduction())
{
    builder.Configuration.AddEnvironmentVariables();
}
else
{
    builder.Configuration.AddUserSecrets<Program>();
}

WebApplication app = builder.Build();

app.Services.GetRequiredService<IDatabaseConnection>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseExceptionHandler("/error-development");
}

if (app.Environment.IsProduction())
{
    app.UseExceptionHandler("/error");
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
