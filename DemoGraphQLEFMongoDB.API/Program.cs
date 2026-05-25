using DemoGraphQLEFMongoDB.API.GraphQL;
using DemoGraphQLEFMongoDB.Application.Queries;
using DemoGraphQLEFMongoDB.Application.Security;
using DemoGraphQLEFMongoDB.Domain.Interfaces;
using DemoGraphQLEFMongoDB.Infrastructure.Persistence;
using DemoGraphQLEFMongoDB.Infrastructure.Repositories;
using DemoGraphQLEFMongoDB.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar MongoDB con EF Core
// Asegúrate de tener tu connection string en appsettings.json
var mongoConnectionString = builder.Configuration.GetConnectionString("MongoDb") ?? "mongodb://jmadmin:jmadmin@devlinux.local:27017/";
var databaseName = builder.Configuration.GetSection("Database:MongoDb")?.Value ?? "DemoGraphQLDB";

var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.ASCII.GetBytes(jwtSettings["Key"] ?? throw new ArgumentNullException("Jwt:Key"));

builder.Services.AddOptions();
builder.Services.AddAuthorizationCore();
builder.Services.AddHttpContextAccessor();

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false; // Solo true en producción con SSL
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

builder.Services.AddDbContext<DemoGraphqlDbContext>(options =>
{
    var clientSettings = MongoClientSettings.FromConnectionString(mongoConnectionString);
    clientSettings.RetryWrites = false;
    var mongoClient = new MongoClient(clientSettings);
    options.UseMongoDB(mongoClient, databaseName);
});

// 2. Inyectar Repositorios
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

builder.Services.AddSingleton<ITokenService, TokenService>();

// 3. Inyectar MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ListarQuery).Assembly));

builder.Services.AddAutoMapper(typeof(ListarQuery).Assembly);

// 4. Configurar GraphQL (HotChocolate)
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddProjections() // Habilita proyecciones
    .AddFiltering()   // Habilita filtros
    .AddSorting()
    .AddAuthorization();   // Habilita ordenamiento 

var app = builder.Build();

app.UseHttpsRedirection();

// Los middlewares de Auth deben ir ANTES de MapGraphQL
app.UseAuthentication();
app.UseAuthorization();

// 5. Mapear endpoint de GraphQL
app.MapGraphQL();

app.Run();