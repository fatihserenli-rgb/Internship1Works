using DataAccessLayer.Entity;
using DataAccessLayer.Repositories;
using System;

namespace Teknoroma.Business.Concrete
{
    public class CustomerManager
    {
        private readonly Repository<Customer> customerRepository = new Repository<Customer>();

        public CustomerManager() {}

        public void AddCustomer(Customer customer)
        {
            var existing = customerRepository.Get(x => x.IdentityNumber == customer.IdentityNumber);
            if (existing != null)
            {
                throw new Exception("Bu TC Kimlik Numarası ile kayıtlı bir müşteri zaten var.");
            }
            customerRepository.Add(customer);
        }

        public Customer GetCustomerByIdentityNumber(string identityNumber)
        {
            return customerRepository.Get(x => x.IdentityNumber == identityNumber && x.IsActive);
        }
    }
}