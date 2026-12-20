//using BO;
using BO;
using DA;

using (var db = new WWWingsDbContext())
{

    var employee = new Employee()
    {
        Lastname = "Kaufmann",
        Firstname = "Bernhard",
        BirhtDate = DateTime.Now,
        EMail = "k.berni@gmail.com",
        MobilePhone = "234532",
        IsActive = true
    };

    db.Employees.Add(employee);
    db.SaveChanges();

    foreach (var item in db.Employees
                        .Where(w => w.IsActive) 
                        .OrderBy(o => o.Lastname)
                        .ThenBy(o => o.Firstname))
    {
        Console.WriteLine(item.FullName);
    }
}