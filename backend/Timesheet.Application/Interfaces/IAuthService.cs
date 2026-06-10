using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Timesheet.Application.Interfaces
{
    public interface IAuthService
    {
        string HashPassword(string password);

        bool VerifyPassword(
            string hashedPassword,
            string providedPassword);
    }
}
