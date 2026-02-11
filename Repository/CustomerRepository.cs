using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HApp.Context;
using HApp.Model;

namespace HApp.Repository
{
    public class CustomerRepository
    {
        public void AddCustomer(Customer customer)
        {
            HAppContext.Customers.Add(customer);
        }
        public Customer? GetCustomer(int id)
        {
            foreach(Customer item in HAppContext.Customers)
            {
                if(item.Id == id)
                {
                    return item;
                }          
            }
            return null;
        }
        public Customer? GetCustomer(string email)
        {
            foreach(Customer item in HAppContext.Customers)
            {
                if(item.Email == email)
                {
                    return item;
                }          
            }
            return null;
        }
        public List<Customer> GetCustomers()
        {
            return HAppContext.Customers;
        }
        
        public void DeleteCustomer(Customer customer)
        {
            HAppContext.Customers.Remove(customer);
        }
    

    }
}