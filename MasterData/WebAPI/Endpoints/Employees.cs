namespace WebAPI.Endpoints;

using BL;
using BO;

public static class Employees
{
    public static void ConfigureEmployeeEndpoints(this WebApplication app)
    {
        app.MapGet("/api/employees", GetAll)
            .WithName("GetEmployees")
            .Produces<IEnumerable<Employee>>(200) 
            .Produces(400);

        app.MapGet("/api/employees{id:int}", GetById)
            .WithName("GetEmployee")
            .Produces<Employee>(200) 
            .Produces(400)
            .Produces(404);
        app.MapDelete("/api/employees/{id:int}", Delete)
            .Produces(204)
            .Produces(404);

        app.MapPost("/api/employees/{id:int}", Create)
            .Produces(201)
            .Produces(400);
    }

    private async static Task<IResult> GetAll(IRepository<Employee> employeeRepository)
    {
        return TypedResults.Ok(await employeeRepository.GetAll());
    }

    private async static Task<IResult> GetById(IRepository<Employee> employeeRepository, int id)
    {
        var result = await employeeRepository.GetById(id);
        if (result == null)
            return TypedResults.NotFound($"Object with {id} does not exist");

        else
            return TypedResults.Ok(result);
    }

    private async static Task<IResult> Delete(IRepository<Employee> employeeRepository, int id)
    {
        var rowsAffected = await employeeRepository.Delete(id);

        return rowsAffected == 0 ? TypedResults.NotFound($"Object with id {id} not found") : TypedResults.NoContent();

    }

    private async static Task<IResult> Create(IRepository<Employee> employeeRepository, Employee obj)
    {
        var rowsAffected = await employeeRepository.Create(obj);

        return rowsAffected == 0 ? TypedResults.BadRequest($"Object not created") : TypedResults.Created();

    }

}
