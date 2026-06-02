var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddHttpClient<AzureSreDemo.Services.AemetService>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "AzureSreDemo API V1");
    c.RoutePrefix = "swagger";
});

app.MapGet("/robots933456.txt", () => Results.Text("User-agent: *\nDisallow:", "text/plain"));

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
