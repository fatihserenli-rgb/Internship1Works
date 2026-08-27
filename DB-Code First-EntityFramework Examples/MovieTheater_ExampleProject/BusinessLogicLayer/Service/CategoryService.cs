using DataAccessLayer.Context;
using DataAccessLayer.Entity;
using DataAccessLayer.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer.Service
{
    public class CategoryService
    {
        public CategoryService() { }

        private EFCategoryServiceDal categoryService = new EFCategoryServiceDal();
        public List<Category> GetAllCategories()
        {
            return categoryService.GetAll();
        }

        public string AddCategory(string name)
        {
            if(string.IsNullOrWhiteSpace(name))
            {
                return "Adding Failed: name cant be null.";
            }
            try
            {
                Category category = new Category();
                category.CategoryName = name;
                categoryService.Insert(category);
                return "Category Added.";
            }
            catch (Exception ex) { 
                return ex.Message;
            }
        }

        public string DeleteCategory(int id) {
            Category? category = categoryService.GetById(id);
            if (category == null)
            {
                return $"Delete Failed: A category with id={id} could not found!";
            }
            try
            {
                categoryService.Delete(category);
                return "Category Deleted.";
            }
            catch (Exception ex) {
                return ex.Message;
            }
        }

        public string UpdateCategory(int id, string name) {
            Category? category = categoryService.GetById(id);
            if (category == null) {
                return $"Update Failed: A category with {id} could not found!";
            }
            if(string.IsNullOrWhiteSpace(name))
            {
                return "Update Failed: category name can't be null!";
            }
            try
            {
                category.CategoryName=name;
                categoryService.Update(category);
                return "Category Updated.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
