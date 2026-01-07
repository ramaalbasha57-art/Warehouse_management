using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using warehousApp.Domain.Models;
using warehousApp.Infrastructure.Repostories;

namespace warehousApp.Application.Services
{
    public class CategoryService
    {
        private readonly IRepostory<Category> _repo;
        public CategoryService (IRepostory<Category> repo)
        {
            _repo = repo;
        }


        // view Category 

        public List<Category> GetAll()
        {
            return _repo.GetAll();
        }
        public void Add(string name)
        {
            var categorys = _repo.GetAll();
            
            var newCategory = new Category
            {
                Id = categorys.Count == 0 ? 1 : categorys.Max(c => c.Id)+1 ,
                Name = name,
            };
            categorys.Add(newCategory);
            _repo.SaveAll(categorys);
        }
        // delete Category 
        public void Delete(int id)
        {
            var categories = _repo.GetAll();
            var categorie = categories.FirstOrDefault(c => c.Id == id);
            if (categorie == null) return;
            categories.Remove(categorie);
            _repo.SaveAll(categories);
        }


    }
}
