using BL;
using BO;
using DA;
using WebAPI.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); //.nuget swashbuckles.aspnetcore
builder.Services.AddDbContext<MasterDataDbContext>();
builder.Services.AddScoped<IRepository<Employee>, EmployeeRepository>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if(app.Environment.IsDevelopment()) 
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();


app.ConfigureEmployeeEndpoints();

app.Run();
