using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HApp.Context;
using HApp.Model;
using HApp.Repository;

namespace HApp.Service
{
    public class CustomerService
    {
        CategoryRepository categoryRepository = new CategoryRepository();
        RoomRepository roomRepository = new RoomRepository();
        CustomerRepository customerRepository = new CustomerRepository();
        UserRepository userRepository = new UserRepository();
        public Customer? RegisterCustomer(string email, string password,string name, string address,string phoneNumber)
        {
            var isExist = userRepository.IsExist(email);
            
            if(isExist ==true)
            {
                return null;
            }

            User user = new User
            {
                Id = HAppContext.Users.Count + 1,
                Email = email,
                PassWord = password,
                Role = "app_customer"
            };
            userRepository.AddUser(user);

            Customer customer = new Customer()
            {
                Id = HAppContext.Customers.Count + 1,
                Name = name,
                Email = email,
                Address = address,
                PhoneNumber = phoneNumber,
            };
            customerRepository.AddCustomer(customer);
            return customer;
        }

        public List<Customer> GetCustomers()
        {
            var customers = customerRepository.GetCustomers();
            return customers;
        }

        public decimal CheckBalance(string email)
        {
            var customer = customerRepository.GetCustomer(email);
            if(customer == null)
            {
                return 0;
            }
            return customer.Wallet;
        }

        public decimal FundWallet(string email, decimal amount)
        {
            var customer = customerRepository.GetCustomer(email);
            if(customer == null)
            {
                return 0;
            }
            customer.Wallet += amount;
            return customer.Wallet;
        }

       

     
    }  
}