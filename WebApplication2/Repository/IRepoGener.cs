namespace WebApplication2.Repository
{

    public interface IRepoGeneral
    {
        Type EntityType { get; }
        public IEnumerable<object> GetAll();
        }
    public interface IRepoGeneral<T> : IRepoGeneral
    {
        public IEnumerable<T> GetAll();
    }
    

}
