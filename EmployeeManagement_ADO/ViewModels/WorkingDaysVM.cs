using System;

namespace EmployeeManagement_ADO.ViewModels
{
    public class WorkingDaysVM
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int TotalWorkingDays { get; set; }

        public string Message { get; set; }
    }
}

