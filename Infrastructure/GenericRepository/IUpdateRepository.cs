namespace Infrastructure.GenericRepository;

public interface IUpdateRepository<in T> where T : class
{
    /// <summary>
    /// Cập nhật entity theo Id
    /// </summary>
    /// <param name="id">Id của entity cần cập nhật</param>
    /// <param name="entity">Dữ liệu mới</param>
    /// <returns>true nếu cập nhật thành công</returns>
    Task<bool> UpdateAsync(string id, T entity);
}