using DataAccessLayer.Entity;
using DataAccessLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Teknoroma.Business.Concrete
{
    public class CategoryManager
    {
        private readonly Repository<Category> _categoryRepository = new Repository<Category>();

        public CategoryManager(){}

        public void AddCategory(Category category)
        {
            var existing = _categoryRepository.Get(x => x.CategoryName.ToLower() == category.CategoryName.ToLower());
            if (existing != null)
            {
                throw new Exception("Bu kategori adı zaten mevcut!");
            }
            _categoryRepository.Add(category);
        }

        public List<Category> GetAllCategories()
        {
            return _categoryRepository.GetAll(x => x.IsActive).ToList();
        }

        public Category GetCategoryById(int id)
        {
            return _categoryRepository.Get(x => x.Id == id);
        }

        public void UpdateCategory(Category category)
        {
            _categoryRepository.Update(category);
        }

        public void DeleteCategory(Category category)
        {
            _categoryRepository.Delete(category);
        }
    }
}