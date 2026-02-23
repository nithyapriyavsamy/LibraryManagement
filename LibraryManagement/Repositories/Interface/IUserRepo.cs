namespace LibraryManagement.Repositories.Interface
{
    public interface IUserRepo<T, I>
    {
        Task<I> Add(T user);
        Task<T> Get(T user);
        Task<List<T>> GetAll();
    }
}
