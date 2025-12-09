using SistemaNotas.Server.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var cadastroService = new CadastroService();
cadastroService.IniciaizaValoresTeste(); // Inicializa valores para teste
builder.Services.AddSingleton<ICadastroService>(cadastroService);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", builder =>
    {
        // Permite CORs do localhost para as aplicações Back e Front
        builder.WithOrigins("https://localhost:64094", "https://localhost:7126")
               .AllowAnyHeader()
               .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    // Adiciona o CORs apenas no ambiente de desenvolvimento
    app.UseCors("AllowAngular");
}

app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
