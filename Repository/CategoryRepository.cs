using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HApp.Context;
using HApp.Model;

namespace HApp.Repository
{
    public class CategoryRepository
    {
        public bool IsExist(string name)
        {
            foreach (Category item in HAppContext.Categories)
            {
                if(item.Name == name)
                {
                    return true;
                }
            }
            return false;
        }
        public void AddCategory(Category category)
        {
            HAppContext.Categories.Add(category);
        }
        public Category? GetCategory(int id)
        {
            foreach(Category item in HAppContext.Categories)
            {
                if(item.Id == id)
                {
                    return item;
                }          
            }
            return null;
        }
        public List<Category> GetCategories()
        {
            return HAppContext.Categories;
        }
        public List<Category> GetCategory(decimal amount)
        {
            List<Category> listOfCategory = new List<Category>();
            foreach(Category item in HAppContext.Categories)
            {
                if(item.Price <= amount)
                {
                   listOfCategory.Add(item);
                }
            }
            return listOfCategory;
        }
        public void DeleteCategory(Category category)
        {
            HAppContext.Categories.Remove(category);
        }
    }

}