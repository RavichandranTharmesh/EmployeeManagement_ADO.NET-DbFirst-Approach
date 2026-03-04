using System;
using System.Linq;
using EmployeeManagement_ADO.Repositories;
using EmployeeManagement_ADO.Caching;

namespace EmployeeManagement_ADO.Services
{
    public class WorkingDaysService
    {
        HolidayRepository repo = new HolidayRepository();
        MemoryCacheService cache = new MemoryCacheService();

        public int Calculate(DateTime start, DateTime end)
        {
            if (start.DayOfWeek == DayOfWeek.Saturday || start.DayOfWeek == DayOfWeek.Sunday)
                return -1;

            var holidays = repo.GetHolidayDates();

            int count = 0;

            for (DateTime d = start.Date; d <= end.Date; d = d.AddDays(1))
            {
                if (d.DayOfWeek == DayOfWeek.Saturday || d.DayOfWeek == DayOfWeek.Sunday)
                    continue;

                bool isHoliday = holidays.Any(h => h.Date == d.Date);
                if (isHoliday)
                    continue;

                count++;
            }

            return count;
        }

    }
}
