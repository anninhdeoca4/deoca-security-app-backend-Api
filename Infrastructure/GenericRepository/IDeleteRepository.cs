namespace Infrastructure.GenericRepository;

public interface IDeleteRepository
{
    /// <summary>
    /// Xóa entity theo Id
    /// </summary>
    /// <param name="id">Id của entity cần xóa</param>
    /// <returns></returns>
    Task DeleteByIdAsync(string id);
}