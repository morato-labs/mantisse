using Mantisse.Identity.Bootstrap;

var builder = WebApplication.CreateBuilder(args);

// Registra no contêiner da API os componentes configurados pelo Bootstrap,
// que inclui os serviços de persistência da Infrastructure.
// Informa ao Bootstrap se deve usar os certificados locais de desenvolvimento.
builder.Services.AddIdentityBootstrap(
    builder.Configuration,
    builder.Environment.IsDevelopment());

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Executa a autenticação do ASP.NET Core antes de encaminhar as requisições aos endpoints.
app.UseAuthentication();

app.UseAuthorization();


app.MapControllers();

app.Run();
