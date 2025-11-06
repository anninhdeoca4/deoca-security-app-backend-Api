using System;

namespace Infrastructure.GenericRepository.Read;

public interface IGetsAsync<T> where T : class
{
    /// <summary>
    /// Lấy tất cả entity
    /// </summary>
    /// <returns></returns>
    Task<IEnumerable<T>> GetsAsync();
}
