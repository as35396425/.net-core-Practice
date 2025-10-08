namespace WebApplication2.Repository
{
    
    public interface IBaseRepo<T> 
    {

        void Add(T entity);

        public IQueryable<T> GetAll();
    }

}
