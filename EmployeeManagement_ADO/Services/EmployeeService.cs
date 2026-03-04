using System.Collections.Generic;
using EmployeeManagement_ADO.Models;
using EmployeeManagement_ADO.Repositories;
using EmployeeManagement_ADO.Caching;

namespace EmployeeManagement_ADO.Services
{
    public class EmployeeService
    {
        private EmployeeRepository repo = new EmployeeRepository();
        private MemoryCacheService cache = new MemoryCacheService();

        private string EMP_LIST_KEY = "emp_list";

        public List<Employee> GetAll()
        {
            return cache.Cached(EMP_LIST_KEY, () => repo.GetAll());
        }

        public Employee GetById(int id)
        {
            return repo.GetById(id);
        }

        public void Add(Employee e)
        {
            repo.Add(e);
            cache.Remove(EMP_LIST_KEY); 
        }

        public void Update(Employee e)
        {
            repo.Update(e);
            cache.Remove(EMP_LIST_KEY); 
        }

        public void Delete(int id)
        {
            repo.Delete(id);
            cache.Remove(EMP_LIST_KEY); 
        }
    }
}
