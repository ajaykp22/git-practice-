using Timesheet.Domain.Common;
using Timesheet.Domain.Enums;

namespace Timesheet.Domain.Entities;

public class UserAddress : BaseEntity
{
    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public UserAddress AddressType { get; set; }

    public string AddressLine1 { get; set; } = string.Empty;

    public string? AddressLine2 { get; set; }

    public string City { get; set; } = string.Empty;

    public string State { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public string PostalCode { get; set; } = string.Empty;

    public string PrimaryPhoneNumber { get; set; } = string.Empty;

    public string? AlternatePhoneNumber { get; set; }

    public bool IsPrimary { get; set; }
}