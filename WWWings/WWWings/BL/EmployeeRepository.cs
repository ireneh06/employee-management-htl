using BO;
using DA;
using Microsoft.EntityFrameworkCore;

namespace BL
{
    public class EmployeeRepository : IRepository<Employee>
    {

        private readonly WWWingsDbContext db;

        public EmployeeRepository(WWWingsDbContext db)
        {
            this.db = db;
        } 

        public async Task<IEnumerable<Employee>> GetAll()
        {
            return await db.Employees 
                .AsNoTracking()         
                .ToListAsync();          
        }

        public async Task<Employee?> GetById(int id)
        {
            return await db.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);
        }


        public Task<int> Create(Employee obj)
        {
            throw new NotImplementedException();
        }

        public Task<int> Delete(int id)
        {
            throw new NotImplementedException();
        }


        public Task<int> Update(Employee obj)
        {
            throw new NotImplementedException();
        }
    }
}
