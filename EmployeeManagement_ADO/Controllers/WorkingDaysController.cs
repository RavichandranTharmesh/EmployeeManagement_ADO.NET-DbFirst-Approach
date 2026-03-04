using System;
using System.Web.Mvc;
using EmployeeManagement_ADO.Models;
using EmployeeManagement_ADO.Repositories;
using EmployeeManagement_ADO.Services;

namespace EmployeeManagement_ADO.Controllers
{
    public class WorkingDaysController : Controller
    {
        WorkingDaysService service = new WorkingDaysService();
        HolidayRepository repo = new HolidayRepository();

      
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(DateTime startDate, DateTime endDate)
        {
            int result = service.Calculate(startDate, endDate);

            if (result == -1)
                ViewBag.Message = "Start date cannot be Saturday or Sunday.";
            else
                ViewBag.Message = "Working days = " + result;

            return View();
        }

    

        public ActionResult HolidayList()
        {
            var list = repo.GetAll();
            return View(list);
        }

        public ActionResult AddHoliday()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddHoliday(DateTime HolidayDate, string HolidayName)
        {
            if (repo.ExistsDate(HolidayDate))
            {
                ViewBag.Msg = "This date already exists!";
                return View();
            }

            PublicHoliday h = new PublicHoliday();
            h.HolidayDate = HolidayDate.Date;
            h.HolidayName = HolidayName;

            repo.Add(h);
            return RedirectToAction("HolidayList");
        }

        public ActionResult EditHoliday(int id)
        {
            var data = repo.GetById(id);
            return View(data);
        }

        [HttpPost]
        public ActionResult EditHoliday(PublicHoliday model)
        {
            if (repo.ExistsDateExceptId(model.HolidayDate, model.Id))
            {
                ViewBag.Msg = "This date already exists!";
                return View(model);
            }

            repo.Update(model);
            return RedirectToAction("HolidayList");
        }

        public ActionResult DeleteHoliday(int id)
        {
            var data = repo.GetById(id);
            return View(data);
        }

        [HttpPost]
        public ActionResult DeleteHoliday(PublicHoliday model)
        {
            repo.Delete(model.Id);
            return RedirectToAction("HolidayList");
        }
    }
}
