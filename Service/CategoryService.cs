using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HApp.Context;
using HApp.Model;
using HApp.Repository;

namespace HApp.Service
{
    public class CategoryService
    {
        CategoryRepository categoryRepository = new CategoryRepository();
        public Category? CreateCategory(string name, string description,decimal price)
        {
            bool exists = categoryRepository.IsExist(name);
            if(exists == true)
            {
                return null;
            }
            Category category = new Category()
            {
                Id = HAppContext.Categories.Count + 1,
                Name = name,
                Description = description,
                Price = price
            };
            categoryRepository.AddCategory(category);
            return category;
        }

        public List<Category> GetCategories()
        {
            var categories = categoryRepository.GetCategories();
            return categories;
        }

       
    }
}