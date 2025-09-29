using APIManytoMany.Application;
using APIManytoManysln.Domain;
using ManytoMany.Infrastructure;
using ManytoManysln.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<UserPostContext>(opt => opt.UseSqlServer(builder.Configuration.GetConnectionString("ManytoMany")));
builder.Services.AddScoped<IUserPost<User, int>, UserRepository>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<IUserPost<Post, int>, PostRepository>();
builder.Services.AddScoped<PostService>();

builder.Services.AddControllers()
    .AddJsonOptions(
    opt => opt.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
