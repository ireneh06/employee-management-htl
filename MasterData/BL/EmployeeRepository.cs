using BO;
using DA;
using Microsoft.EntityFrameworkCore;

namespace BL
{
    public class EmployeeRepository : IRepository<Employee>
    {

        private readonly MasterDataDbContext db;

        public EmployeeRepository(MasterDataDbContext db)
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


        public async Task<int> Create(Employee obj)
        {
            if(obj != null)
            {
                db.Employees.Add(obj);
                return await db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<int> Delete(int id)
        {
            var obj = await db.Employees.FirstOrDefaultAsync(u => u.Id == id);
            if(obj != null)
            {
                db.Employees.Remove(obj);
                return await db.SaveChangesAsync();
            }
            return 0;
        }


        public Task<int> Update(Employee obj)
        {
            throw new NotImplementedException();
        }
    }
}
