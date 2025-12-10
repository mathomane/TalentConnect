using WeCare.CoreLib.Models;

namespace WeCareWebApis.Interfaces
{
    public interface ICustomerService
    {
        List<Customer> GetAllCustomers();
        Customer? GetCustomerById(int id);
        bool CustomerExists(int id);
        Customer CreateCustomer(Customer customer);
        void DeleteCustomerById(int id);
        Customer EditCustomer(Customer customer);
    }
}