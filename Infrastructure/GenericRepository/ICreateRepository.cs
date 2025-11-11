namespace Infrastructure.GenericRepository
{
    public interface ICreateRepository<in T> where T : class
    {
        /// <summary>
        /// Tạo mới entity
        /// </summary>
        /// <param name="entity">Dữ liệu của entity cần tạo mới</param>
        /// <returns></returns>
        Task CreateAsync(T entity);
    }
}