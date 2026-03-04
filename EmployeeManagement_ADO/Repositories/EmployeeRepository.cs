using System.Collections.Generic;
using System.Linq;
using EmployeeManagement_ADO.Models;

namespace EmployeeManagement_ADO.Repositories
{
    public class EmployeeRepository
    {
        EmployeeManagementDBEntities db = new EmployeeManagementDBEntities();

        public List<Employee> GetAll()
        {
            return db.Employees.ToList();
        }

        public Employee GetById(int id)
        {
            return db.Employees.FirstOrDefault(x => x.Id == id);
        }

        public void Add(Employee emp)
        {
            db.Employees.Add(emp);
            db.SaveChanges();
        }

        public void Update(Employee emp)
        {
            var old = db.Employees.FirstOrDefault(x => x.Id == emp.Id);
            old.Name = emp.Name;
            old.Email = emp.Email;
            old.JobPosition = emp.JobPosition;
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            var old = db.Employees.FirstOrDefault(x => x.Id == id);
            if (old != null)
            {
                db.Employees.Remove(old);
                db.SaveChanges();
            }
        }

    }
}
