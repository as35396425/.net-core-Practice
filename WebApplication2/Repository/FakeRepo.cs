<<<<<<< HEAD
﻿using WebApplication2.Models;
=======
﻿using System.Collections.Generic;
using System.Xml.Linq;

>>>>>>> c5822f47e1afc641c9aa754f6f731de6ef83e19c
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

<<<<<<< HEAD
        private readonly ProductContext _context;


        public Repo(ProductContext context)
        {
            _context = context;
=======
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
>>>>>>> c5822f47e1afc641c9aa754f6f731de6ef83e19c
        }

        public IQueryable<T> GetAll()
        {

<<<<<<< HEAD
            var r = _context.AspNetUsers.AsQueryable();

            var res = r.Select(c => new
            {
                c.Id,
                c.UserName,
            });

            return res as IQueryable<T>;
        }


    }
=======
            return _items.AsQueryable();
        }
    }


>>>>>>> c5822f47e1afc641c9aa754f6f731de6ef83e19c

}
