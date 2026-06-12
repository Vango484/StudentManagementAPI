// API për Menaxhimin e Studentëve - Konfigurimi i Programit

var builder = WebApplication.CreateBuilder(args);

// Shto shërbimet tek kontejneri
builder.Services.AddControllers();

// Shto Swagger për dokumentimin e API-t
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opcione =>
{
    opcione.SwaggerDoc("v1", new() 
    { 
        Title = "API për Menaxhimin e Studentëve",
        Version = "v1",
        Description = "API e thjeshtë për menaxhimin e të dhënave të studentëve me operacione CRUD"
    });
});

// Shto CORS për të lejuar kërkesa nga burime të ndryshme
builder.Services.AddCors(opcione =>
{
    opcione.AddPolicy("LejoGjithashtu", politika =>
    {
        politika.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Konfiguro HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(opcione =>
    {
        opcione.SwaggerEndpoint("/swagger/v1/swagger.json", "API për Menaxhimin e Studentëve v1");
        opcione.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.UseCors("LejoGjithashtu");
app.UseAuthorization();
app.MapControllers();

app.Run();
