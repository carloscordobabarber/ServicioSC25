using JobsData;           
using Microsoft.EntityFrameworkCore;
using Bogus; // Asegúrate de tener este using

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "ServicioSC25 API", Version = "v1" });
});

builder.Services.AddDbContext<ContextDB>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "ServicioSC25 API v1");
    });

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ContextDB>();
    db.Database.Migrate();

    // Seeding para la tabla Jobs usando Bogus
    if (!db.Jobs.Any())
    {
        var faker = new Faker<Domain.Job>()
            .RuleFor(j => j.Title, f => {
                var title = f.Name.JobTitle();
                return title.Length > 20 ? title.Substring(0, 20) : title;
            })
            .RuleFor(j => j.Description, f => {
                var desc = f.Lorem.Sentence(10, 20);
                return desc.Length > 1000 ? desc.Substring(0, 1000) : desc;
            })
            .RuleFor(j => j.Salary, f => f.Random.Int(20000, 100000))
            .RuleFor(j => j.PostedDate, f => f.Date.Past(2))
            .RuleFor(j => j.Location, f => {
                var city = f.Address.City();
                return city.Length > 20 ? city.Substring(0, 20) : city;
            })
            .RuleFor(j => j.Company, f => {
                var name = f.Company.CompanyName();
                return name.Length > 20 ? name.Substring(0, 20) : name;
            })
            .RuleFor(j => j.JobType, f => f.PickRandom("FullTime", "PartTime", "Remote", "Hybrid"));

        var jobs = faker.Generate(200);
        db.Jobs.AddRange(jobs);
        db.SaveChanges();
    }
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.MapFallbackToFile("/index.html");

app.Run();
