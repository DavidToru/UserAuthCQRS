using MediatR;
using Microsoft.EntityFrameworkCore;
using UserAuthCQRS.Application.Commands;
using UserAuthCQRS.Application.Interfaces;
using UserAuthCQRS.Infrastructure;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Signupcommand).Assembly));
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IUserRepository, UserRepository>();
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();