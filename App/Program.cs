using Data.Dtos.Schools;
using Data.Mapping;
using Data.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateDefaultBuilder();

builder.ConfigureServices(services =>
{
    services.AddSingleton<Mapper>();
});

var app = builder.Build();

var mapper = app.Services.GetRequiredService<Mapper>();

var a = mapper.Map(new Student
{
    Id = 1,
    Number = 2,
    Birthday = DateTime.Now,
    Name = "kemal",
    Surname = "ali",
    School = new School
    {
        Id = 1,
        Country = "tr",
        Name = "okul",
        Type = 1
    }
});

var b = mapper.Map(new SchoolAddDto
{
    Country = "tr",
    SchoolName = "al"
});

mapper.Map(new SchoolUpdateDto
{
    Country = "ab",
    SchoolId = 2,
    SchoolName = "oku",
}, b);

app.Run();