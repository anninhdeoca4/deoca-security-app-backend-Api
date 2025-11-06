namespace Infrastructure.GenericRepository.Read;

public interface IGetByIdAsync<T> where T: class
{
    /// <summary>
    /// Lấy entity theo Id
    /// </summary>
    /// <param name="id">Id của entity cần lấy</param>
    /// <returns></returns>
    Task<T?> GetByIdAsync(int id);
}
