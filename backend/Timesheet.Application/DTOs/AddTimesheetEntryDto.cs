using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Timesheet.Application.DTOs;

public class AddTimesheetEntryDto
{
    public int ProjectId { get; set; }

    public DateOnly WorkDate { get; set; }

    public decimal Hours { get; set; }

    public string Description { get; set; }
        = string.Empty;
}