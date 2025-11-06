using System;
using System.Linq.Expressions;

namespace Infrastructure.GenericRepository.Read;

public interface IGetsByPropertyAsync<T> where T : class
{
    /// <summary>
    /// Lấy nhiều entity theo điều kiện property
    /// </summary>
    /// <param name="predicate">Điều kiện để lấy entity, vd: x => x.Id == id</param>
    /// <returns></returns>
    Task<IEnumerable<T>> GetsByPropertyAsync(Expression<Func<T, bool>> predicate);
}
