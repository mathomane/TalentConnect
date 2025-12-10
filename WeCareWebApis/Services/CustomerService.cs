using WeCare.CoreLib.Models;
using WeCareWebApis.Data;
using WeCareWebApis.Interfaces;

namespace WeCareWebApis.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly WeCareDbContext _context;

        public CustomerService(WeCareDbContext context)
        {
            _context = context;
        }

        public List<Customer> GetAllCustomers()
        {
            return _context.Customers.ToList();
        }

        public Customer? GetCustomerById(int id)
        {
            return _context.Customers.FirstOrDefault(c => c.CustomerId == id);
        }

        public bool CustomerExists(int id)
        {
            return _context.Customers.Any(e => e.CustomerId == id);
        }

        public Customer CreateCustomer(Customer customer)
        {
            _context.Customers.Add(customer);
            _context.SaveChanges();

            return GetCustomerById(customer.CustomerId) ?? customer;
        }

        public void DeleteCustomerById(int id)
        {
            Customer? customer = GetCustomerById(id);

            if (customer != null)
            {
                _context.Customers.Remove(customer);
                _context.SaveChanges();
            }
        }

        public Customer EditCustomer(Customer customer)
        {
            Customer? existingCustomer = GetCustomerById(customer.CustomerId);

            if (existingCustomer != null)
            {
                existingCustomer.UserId = customer.UserId;
                existingCustomer.FirstName = customer.FirstName;
                existingCustomer.LastName = customer.LastName;
                existingCustomer.PhoneNumber = customer.PhoneNumber;
                existingCustomer.Address = customer.Address;

                _context.SaveChanges();
                return existingCustomer;
            }
            return customer;
        }
    }
}