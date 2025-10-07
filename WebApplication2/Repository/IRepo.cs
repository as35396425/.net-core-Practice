namespace WebApplication2.Repository
{

    public interface IRepo<T>
    {
        public IQueryable<T> GetAll();
    }
    

}
