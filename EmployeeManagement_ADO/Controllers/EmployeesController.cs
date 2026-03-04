using System.Web.Mvc;
using EmployeeManagement_ADO.Models;
using EmployeeManagement_ADO.Services;

namespace EmployeeManagement_ADO.Controllers
{
    public class EmployeesController : Controller
    {
        EmployeeService service = new EmployeeService();

        public ActionResult Index()
        {
            var data = service.GetAll();
            return View(data);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Employee emp)
        {
            service.Add(emp);
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var data = service.GetById(id);
            return View(data);
        }

        [HttpPost]
        public ActionResult Edit(Employee emp)
        {
            service.Update(emp);
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var data = service.GetById(id);
            return View(data);
        }

        [HttpPost]
        public ActionResult Delete(Employee emp)
        {
            service.Delete(emp.Id);
            return RedirectToAction("Index");
        }
    }
}
