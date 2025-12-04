using Tasks.Application.UseCases.Task.Delete;
using Tasks.Application.UseCases.Task.GetAll;
using Tasks.Application.UseCases.Task.GetById;
using Tasks.Application.UseCases.Task.Register;
using Tasks.Application.UseCases.Task.Update;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddRouting(e => e.LowercaseUrls = true);

builder.Services.AddScoped<RegisterTaskUseCase>();
builder.Services.AddScoped<GetAllTaskUseCase>();
builder.Services.AddScoped<GetTaskByIdUseCase>();
builder.Services.AddScoped<UpdateTaskUseCase>();
builder.Services.AddScoped<DeleteTaskUseCase>();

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
