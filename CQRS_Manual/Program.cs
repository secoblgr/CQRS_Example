using CQRS_Example.Manual_CQRS.Handlers.CommandHandlers;
using CQRS_Example.Manual_CQRS.Handlers.QueryHandlers;
using CQRS_Manual.Manual_CQRS.Handlers.CommandHandlers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//cqrs üzerinde kullandýgýmýz servislerimizi ekledik.
builder.Services.AddScoped<CreateProductCommandHandler>();
builder.Services.AddScoped<DeleteProductCommandHandler>();
builder.Services.AddScoped<GetAllProductQueryHandler>();
builder.Services.AddScoped<GetByIdProductQueryHandler>();
builder.Services.AddScoped<UpdateProductCommandHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
