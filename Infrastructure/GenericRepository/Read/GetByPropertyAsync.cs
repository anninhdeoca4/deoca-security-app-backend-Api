using System.Linq.Expressions;

namespace Infrastructure.GenericRepository.Read;

public interface IGetByPropertyAsync<T> where T : class
{
    /// <summary>
    /// Lấy entity theo điều kiện property
    /// </summary>
    /// <param name="predicate">Điều kiện để lấy entity, vd: x => x.Id == id</param>
    /// <returns></returns>
    Task<T?> GetByPropertyAsync(Expression<Func<T, bool>> predicate);
}
