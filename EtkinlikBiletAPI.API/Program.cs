using EtkinlikBiletAPI.Core.Interfaces;

using EtkinlikBiletAPI.Data;

using EtkinlikBiletAPI.Data.Repositories;

using Microsoft.EntityFrameworkCore;

using EtkinlikBiletAPI.Service.Services;

using EtkinlikBiletAPI.Core.Entities;



var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>

{

    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"), option =>

    {

        option.MigrationsAssembly("EtkinlikBiletAPI.Data");

    });

});


builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped(typeof(IService<>), typeof(Service<>));

builder.Services.AddScoped<IService<Event>, EventService>();

builder.Services.AddAuthorization();

builder.Services.AddOpenApi();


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