using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace Timesheet.Application.DTOs;

public class RejectTimesheetDto
{
    [Required(ErrorMessage = "Comment is required")]
    [MinLength(5, ErrorMessage = "Comment must be at least 5 characters")]
    public string Comment { get; set; } = string.Empty;
}