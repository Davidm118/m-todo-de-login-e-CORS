using Exo.WebApi.Contexts;
using Exo.WebApi.Repositories;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Adiciona o contexto do banco de dados
builder.Services.AddScoped<ExoContext>();

// Adiciona os repositórios
builder.Services.AddTransient<ProjetoRepository>();
builder.Services.AddTransient<UsuarioRepository>();

// Adiciona controladores
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuração de autenticação JWT
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "JwtBearer";
    options.DefaultChallengeScheme = "JwtBearer";
})
.AddJwtBearer("JwtBearer", options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        // Valida quem está solicitando
        ValidateIssuer = true,

        // Valida quem está recebendo
        ValidateAudience = true,

        // Valida se o tempo de expiração será respeitado
        ValidateLifetime = true,

        // Chave de criptografia para validar assinatura do token
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("sua_chave_super_secreta_123!") // substitua por chave forte
        ),

        // Define tolerância de expiração do token
        ClockSkew = TimeSpan.FromMinutes(30),

        // Issuer e Audience
        ValidIssuer = "exoapi.webapi",
        ValidAudience = "exoapi.webapi"
    };
});

var app = builder.Build();

// Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

// Habilita autenticação e autorização
app.UseAuthentication();
app.UseAuthorization();

// Map Controllers
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.Run();
