namespace WebAPI.Endpoints;

using BL;
using BO;

public static class Employees
{
    public static void ConfigureEmployeeEndpoints(this WebApplication app)
    {
        app.MapGet("/api/employees", GetAll) 
            .WithName("GetEmployees")
            .Produces<IEnumerable<Employee>>(200);
    }

    private async static Task<IResult> GetAll(IRepository<Employee> employeeRepository)
    {
        return TypedResults.Ok(await employeeRepository.GetAll());
    }
}
