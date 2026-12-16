using gestion_almacen.Data;
using gestion_almacen.Services.Implements;
using gestion_almacen.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// configuracion
builder.Services.AddControllers();
builder.Services.AddScoped<DapperDbContext>();
builder.Services.AddScoped<IUsuario,UsuarioService>();
builder.Services.AddScoped<EmpresaService>();
builder.Services.AddScoped<IProducto, ProductoService>();
builder.Services.AddScoped<IAuth, AuthService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//jwt
builder.Services.AddAuthentication();

//CORS

builder.Services.AddCors(opcion =>
{
    opcion.AddPolicy("PermitirAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("PermitirAngular");

app.UseAuthorization();

app.MapControllers();

app.Run();
