namespace LibraryManagement.Repositories.Interface
{
    public interface IUserRepo<T, I>
    {
        I Add(T user);
        T Get(T user);
        List<T> GetAll();
    }
}
