using Microsoft.EntityFrameworkCore;
using ValetaxTest.Abstractions.Repositories;
using ValetaxTest.Data;
using ValetaxTest.Endpoints;
using ValetaxTest.Middleware;
using ValetaxTest.Services;
using ValetaxTest.Services.Contracts;

namespace ValetaxTest;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddScoped<IExceptionLogger, ExceptionLogger>();
        builder.Services.AddScoped<IUnitOfWork, ValetaxTest.Infrastructure.Repositories.UnitOfWork>();
        builder.Services.AddScoped<TreeService>();
        builder.Services.AddScoped<JournalService>();

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseMiddleware<ExceptionMiddleware>();

        app.MapTreeEndpoints();
        app.MapJournalEndpoints();

        app.Run();
    }
}
