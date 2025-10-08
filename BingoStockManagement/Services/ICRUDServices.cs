using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BingoStockManagement.Services;

public interface ICRUDServices<T, ID>
{
    static abstract Task<IEnumerable<T>> GetAll();
    static abstract Task<IEnumerable<T>> GetByName(string name);
    static abstract Task<T> GetById(ID id);
    static abstract Task<ID> Add(T entity);
    static abstract Task<bool> Update(T entity);
    static abstract Task<bool> Delete(ID id);
}
