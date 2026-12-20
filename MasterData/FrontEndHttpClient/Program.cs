using BO;
using System.Net.Http.Json;

HttpClient client = new HttpClient();
try
{
	var responseBody = await client.GetFromJsonAsync<List<Employee>>(@"https://localhost:7239/api/employees");

	foreach (var item in responseBody)
	{
        Console.WriteLine(item.FullName);
    }
}
catch (HttpRequestException e)
{
    Console.WriteLine("\nException Caught!");
    Console.WriteLine("Message : {0}", e.Message);
}