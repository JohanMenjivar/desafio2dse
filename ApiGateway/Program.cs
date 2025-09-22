using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

builder.Services.AddOcelot();

// Comentar o eliminar autenticación temporalmente
// builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//     .AddJwtBearer("Bearer", options =>
//     {
//         options.Authority = "https://your-auth-server";
//         options.Audience = "api1";
//         options.RequireHttpsMetadata = false;
//     });

var app = builder.Build();

app.UseOcelot().Wait();

// Comentar estas líneas para no usar autenticación
// app.UseAuthentication();
// app.UseAuthorization();

app.Run();
