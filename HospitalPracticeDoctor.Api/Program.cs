using HospitalPracticeDoctor.Api.Middleware;
using HospitalPracticeDoctor.Application;
using HospitalPracticeDoctor.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Hospital Practice Doctor API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseMiddleware<AppExceptionHandlerMiddleware>();
app.UseMiddleware<DatabaseExceptionMiddleware>();
app.UseHttpsRedirection();
app.MapControllers();
app.Run();

public partial class Program { }