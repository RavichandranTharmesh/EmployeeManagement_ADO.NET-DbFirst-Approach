using System;
using System.Collections.Generic;
using System.Linq;
using EmployeeManagement_ADO.Models;

namespace EmployeeManagement_ADO.Repositories
{
    public class HolidayRepository
    {
        EmployeeManagementDBEntities db = new EmployeeManagementDBEntities();

        public List<PublicHoliday> GetAll()
        {
            return db.PublicHolidays.OrderByDescending(x => x.HolidayDate).ToList();
        }

        public List<DateTime> GetHolidayDates()
        {
            return db.PublicHolidays.Select(x => x.HolidayDate).ToList();
        }

        public PublicHoliday GetById(int id)
        {
            return db.PublicHolidays.FirstOrDefault(x => x.Id == id);
        }

        public void Add(PublicHoliday h)
        {
            db.PublicHolidays.Add(h);
            db.SaveChanges();
        }

        public void Update(PublicHoliday h)
        {
            var old = db.PublicHolidays.FirstOrDefault(x => x.Id == h.Id);
            if (old == null) return;

            old.HolidayDate = h.HolidayDate.Date;
            old.HolidayName = h.HolidayName;
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            var old = db.PublicHolidays.FirstOrDefault(x => x.Id == id);
            if (old == null) return;

            db.PublicHolidays.Remove(old);
            db.SaveChanges();
        }

        public bool ExistsDate(DateTime date)
        {
            return db.PublicHolidays.Any(x => x.HolidayDate == date.Date);
        }

        public bool ExistsDateExceptId(DateTime date, int id)
        {
            return db.PublicHolidays.Any(x => x.HolidayDate == date.Date && x.Id != id);
        }
    }
}
