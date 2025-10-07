using WebApplication2.Models;
namespace WebApplication2.Repository
{
    public class FakeRepoGeneral<T> : IRepoGeneral<T>
    {

        public Type EntityType => typeof(T);

        //private List<T> items = new();

        public IEnumerable<object> GetAll()
        {
            return ((IRepoGeneral<T>)this).GetAll().Cast<object>();
        }
        
        IEnumerable<T> IRepoGeneral<T>.GetAll()
        {
            var items = new List<Students>
            {
                new Students()
                {
                    Id = 2,
                    Name = "Jane Smith",
                    Dob = new DateTime(1999, 5, 15),
                    Email = ""
                },           new Students()
                {
                    Id = 5,
                    Name = "Jane Smith",
                    Dob = new DateTime(1999, 5, 15),
                    Email = ""
                }

            };
            return items.Cast<T>();
        }


    }
    public class FakeRepoG2<T> : IRepoGeneral<T>
    {

        public Type EntityType => typeof(T);

        public IEnumerable<object> GetAll()
        {
            return ((IRepoGeneral<T>)this).GetAll().Cast<object>();
        }

        IEnumerable<T> IRepoGeneral<T>.GetAll()
        {
            var items = new List<Product>
            {
                new Product()
                {
                    ProductId = 1,
                    Name = "Product A",
                    Price = 99,
                    Description = "Description for Product A",
                }

            };
            return items.Cast<T>();

        }
        
    }

    

    public class RepoG<T> : IRepo<T>
    {

        private readonly ProductContext _context;


        public RepoG(ProductContext context)
        {
            _context = context;
        }

        public IQueryable<T> GetAll()
        {

            var r = _context.AspNetUsers.AsQueryable();

            var res = r.Select(c => new
            {
                c.Id,
                c.UserName,
            });

            return res as IQueryable<T>;
        }


    }

}
