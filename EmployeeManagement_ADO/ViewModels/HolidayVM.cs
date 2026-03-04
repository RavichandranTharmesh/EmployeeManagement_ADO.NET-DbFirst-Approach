using System;
using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement_ADO.ViewModels
{
    public class HolidayVM
    {
        [Required]
        public DateTime HolidayDate { get; set; }

        [Required]
        public string HolidayName { get; set; }
    }
}
