using WebApplication2.Models;
namespace WebApplication2.Repository
{
    public class FakeRepo<T> : IRepo<T> where T : Students
    {

        private List<Students> items = new();


        public IQueryable<T> GetAll()
        {
            items.Add(new Students()
            {
                Id = 2,
                Name = "Jane Smith",
                Dob = new DateTime(1999, 5, 15),
                Email = ""
            });
            return (IQueryable<T>)items.AsQueryable();
        }
    }
    public class FakeRepo2<T> : IRepo<T>
    {

        private List<Students> items = new();


        public IQueryable<T> GetAll()
        {
            items.Add(new Students()
            {
                Id = 2,
                Name = "Upchuck",
                Dob = new DateTime(1999, 5, 15),
                Email = ""
            });
            return (IQueryable<T>)items.AsQueryable();
        }
    }

    public class Repo<T> : IRepo<T>
    {

        private readonly ProductContext _context;


        public Repo(ProductContext context)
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
