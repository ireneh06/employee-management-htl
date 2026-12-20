using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL;

public interface IRepository<T> where T : class 
{
    public Task<IEnumerable<T>> GetAll();
    public Task<T?> GetById(int id);
    public Task<int> Create(T obj);
    public Task<int> Update(T obj);
    public Task<int> Delete(int id);

}
