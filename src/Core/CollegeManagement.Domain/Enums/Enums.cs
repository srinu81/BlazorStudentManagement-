namespace CollegeManagement.Domain.Enums;

public enum Gender
{
    Male = 1,
    Female = 2,
    Other = 3
}

public enum StudentStatus
{
    Active = 1,
    Inactive = 2,
    Graduated = 3,
    Withdrawn = 4
}

public enum EnrollmentStatus
{
    Enrolled = 1,
    Completed = 2,
    Dropped = 3,
    Suspended = 4
}

public enum CourseStatus
{
    Active = 1,
    Inactive = 2,
    Archived = 3
}

public enum EmployeeType
{
    Lecturer = 1,
    GuestLecturer = 2,
    Admin = 3,
    NonTeaching = 4,
    Librarian = 5,
    Accountant = 6
}

public enum EmployeeStatus
{
    Active = 1,
    OnLeave = 2,
    Resigned = 3,
    Terminated = 4
}

public enum AttendanceStatus
{
    Present = 1,
    Absent = 2,
    Late = 3,
    Excused = 4
}

public enum PaymentMode
{
    Cash = 1,
    Card = 2,
    Upi = 3,
    NetBanking = 4,
    Cheque = 5,
    DemandDraft = 6
}

/// <summary>
/// Lifecycle of a single per-category fee owed by a student. Derived from the sum
/// of payments against the assignment; persisted for fast querying/reporting.
/// </summary>
public enum FeeAssignmentStatus
{
    Pending = 1,
    PartiallyPaid = 2,
    Paid = 3,
    Overdue = 4,
    Waived = 5
}

public enum DocumentOwnerType
{
    Student = 1,
    Employee = 2
}

public enum DocumentCategory
{
    Photo = 1,
    IdProof = 2,
    AddressProof = 3,
    Certificate = 4,
    Marksheet = 5,
    Contract = 6,
    Other = 99
}

public enum NotificationChannelType
{
    Email = 1,
    Sms = 2,
    WhatsApp = 3
}

public enum NotificationStatus
{
    Pending = 1,
    Sent = 2,
    Failed = 3
}
