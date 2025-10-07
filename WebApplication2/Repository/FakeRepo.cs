using System.Collections.Generic;
using System.Xml.Linq;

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
    public class FakeRepo2<T> : IRepo<T> where T : Students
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


    public class FakeRepoProduct<T> : IRepo<T> 
    {



        public IQueryable<T> GetAll()
        {   var items = new List<Product>();
            items.Add(new Product()
            {
                Id = 2,
                Name = "Upchuck",
                Price = 99
            });
            return (IQueryable<T>)items.AsQueryable();
        }
    }
    public class RepoEnum<T> : IBaseRepo<T> 
    {
        
        //readonly IEnumerable<T> _items;


        private readonly List<T> _items = new ();
        

        public void Add(T entity)
        {
            _items.Add(entity);
        }

        public IQueryable<T> GetAll()
        {

            return _items.AsQueryable();
        }
    }



}
