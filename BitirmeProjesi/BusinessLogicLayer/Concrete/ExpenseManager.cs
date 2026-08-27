using DataAccessLayer.Entity;
using DataAccessLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Teknoroma.Business.Concrete
{
    public class ExpenseManager
    {
        private readonly Repository<Expense> _expenseRepository = new Repository<Expense>();

        public ExpenseManager() {}

        public void AddExpense(Expense expense)
        {
            if (expense.ExpenseDate > DateTime.Now)
            {
                throw new Exception("İleri bir tarihe gider kaydı oluşturulamaz!");
            }

            if (expense.Amount <= 0)
            {
                throw new Exception("Gider tutarı sıfırdan büyük olmalıdır.");
            }

            _expenseRepository.Add(expense);
        }

        public List<Expense> GetAllExpenses()
        {
            return _expenseRepository.GetAll(x => x.IsActive).OrderByDescending(x => x.ExpenseDate).ToList();
        }

        public List<Expense> GetExpensesByDateRange(DateTime startDate, DateTime endDate)
        {
            return _expenseRepository.GetAll(x => x.IsActive && x.ExpenseDate >= startDate && x.ExpenseDate <= endDate)
                                     .OrderByDescending(x => x.ExpenseDate)
                                     .ToList();
        }

        public List<Expense> GetExpensesByFilter(DateTime startDate, DateTime endDate, string expenseType)
        {
            if (expenseType == "Tümü" || string.IsNullOrEmpty(expenseType))
            {
                return _expenseRepository.GetAll(x => x.ExpenseDate >= startDate && x.ExpenseDate <= endDate).OrderByDescending(x => x.ExpenseDate).ToList();
            }
            else
            {
                return _expenseRepository.GetAll(x => x.ExpenseDate >= startDate && x.ExpenseDate <= endDate && x.ExpenseType.Contains(expenseType)).OrderByDescending(x => x.ExpenseDate).ToList();
            }
        }

        public void DeleteExpense(int id)
        {
            var expense = _expenseRepository.Get(x => x.Id == id);
            if (expense != null)
            {
                _expenseRepository.Delete(expense);
            }
            else
            {
                throw new Exception("Silinecek gider bulunamadı!");
            }
        }
    }
}