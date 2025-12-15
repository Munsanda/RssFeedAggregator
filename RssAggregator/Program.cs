using FastEndpoints;
using FastEndpoints.Security;
using FastEndpoints.Swagger;
using Microsoft.EntityFrameworkCore;
using RssAggregator.Database;

var bld = WebApplication.CreateBuilder();
bld.Services
    .AddFastEndpoints()
    .SwaggerDocument();

bld.Services.AddAuthenticationJwtBearer(x => x.SigningKey = bld.Configuration["JwtSecret"]);
bld.Services.AddAuthorization();

bld.Services.AddDbContextFactory<Context>(
    options => options.UseNpgsql(bld.Configuration.GetConnectionString("DefaultConnection")));

var app = bld.Build();
app.UseFastEndpoints()
    .UseSwaggerGen()
    .UseAuthentication()
    .UseAuthorization();



app.Run();