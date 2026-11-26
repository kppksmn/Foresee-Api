using Core.Entities;

namespace Core.DTOs;

public class LoginRequestDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public int Channel { get; set; } = 1; // 1 = Admin Dashboard (Admin Only), 2 = Mobile (Admin & Driver)
}

public class RefreshTokenRequestDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}

public record AuthResponseDto(
    string AccessToken,
    string RefreshToken,
    int ExpiresIn,
    long UserId,
    string Username,
    string? Role = null,
    string? EmployeeCode = null,
    string? DisplayName = null,
    string TokenType = "Bearer"
);

public record LicenseInfoDto(
    string LicenseNo,
    DateTime? IssueDate,
    DateTime? ExpirationDate,
    string Status
);

public record VehicleInfoDto(
    long Id,
    string PlateNumber,
    string Model,
    string? VehicleType,
    double Capacity
);

public record DriverProfileDto(
    long Id,
    string EmployeeCode,
    string FirstName,
    string LastName,
    string FullName,
    string Phone,
    string? Email,
    string? IdCardNo,
    DateTime? BirthDate,
    LicenseInfoDto? License,
    VehicleInfoDto? AssignedVehicle
);

public record MobileUserResponseDto(
    long UserId,
    string Username,
    string Role,
    bool IsActive,
    DriverProfileDto? Driver,
    DateTime CreatedAt
);

public record MobileMeResponseDto(
    long UserId,
    string Username,
    string Role,
    bool IsActive,
    DriverProfileDto? Driver,
    DateTime CreatedAt
);

public class JobDto
{
    public long Id { get; set; }
    public string JobNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public long? DriverId { get; set; }
    public string? DriverName { get; set; }
    public long? VehicleId { get; set; }
    public string? VehiclePlate { get; set; }
    public string? VehicleType { get; set; }
    public long? TailVehicleId { get; set; }
    public string? TailVehiclePlate { get; set; }
    public string? TailVehicleType { get; set; }
    public long? SupplierId { get; set; }
    public string? CompanyName { get; set; }
    public string? SupplierName { get; set; }
    public string Status { get; set; } = string.Empty;
    public string PickupLocation { get; set; } = string.Empty;
    public double? PickupLat { get; set; }
    public double? PickupLng { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public string? Companions { get; set; }
    public long? CompanionId { get; set; }
    public string? CompanionName { get; set; }
    public DateTime? ScheduledStartAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? ArrivedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? CancellationReason { get; set; }
    public long? CancelledBy { get; set; }
    public string? CancelledByName { get; set; }
}

public record CreateJobDto(
    string Title,
    string? Description,
    long? DriverId,
    long? VehicleId,
    string PickupLocation,
    double? PickupLat,
    double? PickupLng,
    string? ContactName,
    string? ContactPhone,
    string? Companions,
    DateTime? ScheduledStartAt,
    long? CompanionId = null,
    long? SupplierId = null,
    string? CompanyName = null,
    long? TailVehicleId = null
);

public record UpdateJobDto(
    string Title,
    string? Description,
    long? DriverId,
    long? VehicleId,
    string? Status,
    string? CancellationReason,
    string PickupLocation,
    double? PickupLat,
    double? PickupLng,
    string? ContactName,
    string? ContactPhone,
    string? Companions,
    DateTime? ScheduledStartAt,
    long? CompanionId = null,
    long? SupplierId = null,
    string? CompanyName = null,
    long? TailVehicleId = null
);

public record AssignJobDto(long DriverId, long? VehicleId, long? CompanionId = null, long? TailVehicleId = null);
public record CancelJobDto(string Reason);
public record UpdateJobStatusDto(string Status, string? CancellationReason = null);

public record UserDto(
    long Id,
    string Username,
    string Role,
    bool IsActive,
    DateTime? LastLoginAt,
    DateTime CreatedAt
);

public record CreateUserDto(
    string Username,
    string Password,
    string Role,
    DriverDetailDto? DriverDetail
);

public record UpdateUserDto(
    string Role,
    bool? IsActive,
    string? Password,
    DriverDetailDto? DriverDetail
);

public record WorkplaceDto(
    long? Id,
    string LocationName,
    string? ContactName,
    string? ContactPhone,
    string? WorkplaceAddress,
    string? MapLocationName,
    double? WorkplaceLat,
    double? WorkplaceLng,
    bool IsPrimary = false
);

public record DriverDetailDto(
    string EmployeeCode,
    string FirstName,
    string LastName,
    string Phone,
    string? Email = null,
    string? IdCardNo = null,
    DateTime? BirthDate = null,
    string? LicenseNo = null,
    DateTime? LicenseIssueDate = null,
    DateTime? LicenseExpirationDate = null,
    DateTime? AdrExpirationDate = null,
    long? VehicleId = null,
    string? CompanyName = null,
    string? WorkplaceAddress = null,
    string? MapLocationName = null,
    double? WorkplaceLat = null,
    double? WorkplaceLng = null,
    List<WorkplaceDto>? Workplaces = null,
    string? TitlePrefix = null
);
public record VehicleDto(
    long Id,
    string? VehicleNumber,
    string PlateNumber,
    string? HeadPlateNumber,
    string? TailPlateNumber,
    string? Province,
    DateTime? Wor8ExpirationDate,
    string Model,
    string? VehicleType,
    double Capacity,
    bool IsActive,
    DateTime CreatedAt
);

public record CreateVehicleDto(
    string? VehicleNumber,
    string? HeadPlateNumber,
    string? TailPlateNumber,
    string? Province,
    DateTime? Wor8ExpirationDate,
    string? PlateNumber,
    string? Model,
    string? VehicleType,
    double Capacity,
    long? RefVehicleId = null
);

public record UpdateVehicleDto(
    string? VehicleNumber,
    string? HeadPlateNumber,
    string? TailPlateNumber,
    string? Province,
    DateTime? Wor8ExpirationDate,
    string? PlateNumber,
    string? Model,
    string? VehicleType,
    double Capacity,
    bool IsActive,
    long? RefVehicleId = null
);

public record CreateVehicleTypeDto(
    string Name
);

public record UpdateVehicleTypeDto(
    string Name
);

public record CreatedJobResponseDto(
    long Id,
    string JobNumber,
    string Status
);

public record CreatedEntityResponseDto(
    long Id,
    string? Name
);

public record CreatedUserResponseDto(
    long UserId,
    string Username,
    string Role
);

public class AdminJobListItemDto
{
    public long Id { get; set; }
    public string JobNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public long? DriverId { get; set; }
    public string? DriverName { get; set; }
    public long? VehicleId { get; set; }
    public string? VehiclePlate { get; set; }
    public string? VehicleType { get; set; }
    public long? TailVehicleId { get; set; }
    public string? TailVehiclePlate { get; set; }
    public string? TailVehicleType { get; set; }
    public long? SupplierId { get; set; }
    public string? CompanyName { get; set; }
    public string? SupplierName { get; set; }
    public string Status { get; set; } = string.Empty;
    public string PickupLocation { get; set; } = string.Empty;
    public double? PickupLat { get; set; }
    public double? PickupLng { get; set; }
    public string? ContactName { get; set; }
    public string? ContactPhone { get; set; }
    public string? Companions { get; set; }
    public long? CompanionId { get; set; }
    public string? CompanionName { get; set; }
    public string? ScheduledDate { get; set; }
    public string? ScheduledTime { get; set; }
    public DateTime? ScheduledStartAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? CancellationReason { get; set; }
    public long? CancelledBy { get; set; }
    public string? CancelledByName { get; set; }
    public string? DriverPhone { get; set; }
    public string? DriverEmployeeCode { get; set; }
    public string? CompanionPhone { get; set; }
    public string? CompanionEmployeeCode { get; set; }
}

public class AdminUserListItemDto
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? TitlePrefix { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? CompanyName { get; set; }
    public string? EmployeeId { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? IdCardNo { get; set; }
    public string? BirthDate { get; set; }
    public string? LicenseNo { get; set; }
    public string? LicenseExpiration { get; set; }
    public string? LicenseStatus { get; set; }
    public string? AdrExpirationDate { get; set; }
    public string? AdrStatus { get; set; }
    public string? WorkplaceAddress { get; set; }
    public string? MapLocationName { get; set; }
    public double? WorkplaceLat { get; set; }
    public double? WorkplaceLng { get; set; }
    public long? VehicleId { get; set; }
    public string? VehiclePlate { get; set; }
    public string? VehicleType { get; set; }
    public int ActiveJobsCount { get; set; }
    public List<WorkplaceDto> Workplaces { get; set; } = new();
}

public class AdminVehicleListItemDto
{
    public long Id { get; set; }
    public string? VehicleNumber { get; set; }
    public string PlateNumber { get; set; } = string.Empty;
    public string? HeadPlateNumber { get; set; }
    public string? TailPlateNumber { get; set; }
    public string? Province { get; set; }
    public DateTime? Wor8ExpirationDate { get; set; }
    public string Model { get; set; } = string.Empty;
    public double Capacity { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? VehicleType { get; set; }
    public long? RefVehicleId { get; set; }
    public string? RefPlateNumber { get; set; }
    public string? RefVehicleType { get; set; }
    public DateTime? RefWor8ExpirationDate { get; set; }
    public long? AssignedDriverId { get; set; }
    public string? AssignedDriverName { get; set; }
    public int ActiveJobsCount { get; set; }
}

public class VehicleTypeItemDto
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int VehicleCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ChartStatItemDto
{
    public string Time { get; set; } = string.Empty;
    public int Completed { get; set; }
    public int Inprogress { get; set; }
    public int Cancelled { get; set; }
}

public class ExpiringWor8ItemDto
{
    public long Id { get; set; }
    public string? VehicleNumber { get; set; }
    public string PlateNumber { get; set; } = string.Empty;
    public string? VehicleType { get; set; }
    public string ExpirationDate { get; set; } = string.Empty;
    public int DaysLeft { get; set; }
}

public class ExpiringDriverDocItemDto
{
    public long UserId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string ExpirationDate { get; set; } = string.Empty;
    public int DaysLeft { get; set; }
}

public record DashboardSummaryResponseDto(
    int TotalJobsToday,
    int TotalJobsThisMonth,
    int TotalJobsThisYear,
    int PendingJobs,
    int InProgressJobs,
    int CompletedJobs,
    int CancelledJobs,
    int AvailableDrivers,
    IEnumerable<ChartStatItemDto> HourlyStats,
    IEnumerable<ChartStatItemDto> MonthlyStats,
    IEnumerable<ChartStatItemDto> YearlyStats,
    IEnumerable<ExpiringWor8ItemDto>? ExpiringWor8Vehicles = null,
    IEnumerable<ExpiringDriverDocItemDto>? ExpiringTor4Drivers = null,
    IEnumerable<ExpiringDriverDocItemDto>? ExpiringAdrDrivers = null
);

public class AuditLogListItemDto
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public string? Username { get; set; }
    public string? FullName { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Resource { get; set; } = string.Empty;
    public string? ResourceId { get; set; }
    public string? Details { get; set; }
    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PaginatedListDto<T>
{
    public IEnumerable<T> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public class JobHistoryResponseDto
{
    public IEnumerable<JobDto> Items { get; set; } = [];
    public int TotalCount { get; set; }
}

public class JobHistoryRequestDto
{
    public int? Offset { get; set; } = 25;
    public string? Status { get; set; }
}

public class JobListRequestDto
{
    public int? Offset { get; set; } = 25;
    public int? PageSize { get; set; } = 25;
    public string? Status { get; set; }
    public string? Search { get; set; }
}

public class JobListResponseDto
{
    public IEnumerable<JobDto> Items { get; set; } = [];
    public int TotalCount { get; set; }
}

public class AdminJobListRequestDto
{
    public int? Offset { get; set; }
    public int? Page { get; set; }
    public int? PageSize { get; set; } = 25;
    public string? Search { get; set; }
    public string? Status { get; set; }
    public string? Mode { get; set; }
    public int? Year { get; set; }
    public int? Month { get; set; }
}

public class AdminJobListResponseDto
{
    public IEnumerable<AdminJobListItemDto> Items { get; set; } = [];
    public int TotalCount { get; set; }
}

public record ChangePasswordVerifyRequestDto(string Password);
public record ChangePasswordVerifyResponseDto(string Token, int ExpiresIn);
public record SetNewPasswordRequestDto(string Token, string Password, string ConfirmPassword);
public record ForgotPasswordVerifyRequestDto(string Username, string IdCardNo);
public record RegisterDeviceRequestDto(string DeviceId, string? DeviceName, string? DeviceModel, string? AppVersion, string? FcmToken, string? IpAddress);

public class NotificationItemDto
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string? PayloadJson { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class NotificationListResponseDto
{
    public IEnumerable<NotificationItemDto> Items { get; set; } = [];
    public int UnreadCount { get; set; }
    public int TotalCount { get; set; }
}

public record TestNotificationRequestDto(long? UserId, string? FcmToken, string Title, string Body, string? Type, long? JobId);

public class MenuManagementUpsertMenuRequest
{
    public string NameTh { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string? Endpoint { get; set; }
    public MenuType MenuType { get; set; } = MenuType.Internal;
    public string? ExternalUrl { get; set; }
    public string? TargetPath { get; set; }
    public MenuOpenMode OpenMode { get; set; } = MenuOpenMode.IFrame;
    public MenuAuthenticationMode AuthenticationMode { get; set; } = MenuAuthenticationMode.None;
    public int? ParentId { get; set; }
    public int Seq { get; set; }
    public bool IsPublic { get; set; }
    public bool IsDriver { get; set; }
    public bool IsSupplier { get; set; }
    public bool IsMarketing { get; set; }
    public bool IsRead { get; set; }
    public bool IsCreate { get; set; }
    public bool IsUpdate { get; set; }
    public bool IsDelete { get; set; }
    public bool IsImport { get; set; }
    public bool IsExport { get; set; }
}

public class MenuManagementMenuResponse
{
    public int Id { get; set; }
    public string NameTh { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string? Endpoint { get; set; }
    public MenuType MenuType { get; set; } = MenuType.Internal;
    public string? ExternalUrl { get; set; }
    public string? TargetPath { get; set; }
    public MenuOpenMode OpenMode { get; set; } = MenuOpenMode.IFrame;
    public MenuAuthenticationMode AuthenticationMode { get; set; } = MenuAuthenticationMode.None;
    public int? ParentId { get; set; }
    public int Seq { get; set; }
    public bool IsPublic { get; set; }
    public bool IsDriver { get; set; }
    public bool IsSupplier { get; set; }
    public bool IsMarketing { get; set; }
    public bool IsRead { get; set; }
    public bool IsCreate { get; set; }
    public bool IsUpdate { get; set; }
    public bool IsDelete { get; set; }
    public bool IsImport { get; set; }
    public bool IsExport { get; set; }

    public static MenuManagementMenuResponse From(Menu menu) => new()
    {
        Id = menu.Id,
        NameTh = menu.NameTh,
        NameEn = menu.NameEn,
        Endpoint = menu.Endpoint,
        MenuType = menu.MenuType,
        ExternalUrl = menu.ExternalUrl,
        TargetPath = menu.TargetPath,
        OpenMode = menu.OpenMode,
        AuthenticationMode = menu.AuthenticationMode,
        ParentId = menu.ParentId,
        Seq = menu.Seq,
        IsPublic = menu.IsPublic,
        IsDriver = menu.IsDriver,
        IsSupplier = menu.IsSupplier,
        IsMarketing = menu.IsMarketing,
        IsRead = menu.IsRead,
        IsCreate = menu.IsCreate,
        IsUpdate = menu.IsUpdate,
        IsDelete = menu.IsDelete,
        IsImport = menu.IsImport,
        IsExport = menu.IsExport,
    };
}

public class MenuManagementMenuTreeResponse
{
    public int Id { get; set; }
    public string NameTh { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string? Endpoint { get; set; }
    public MenuType MenuType { get; set; } = MenuType.Internal;
    public string? ExternalUrl { get; set; }
    public string? TargetPath { get; set; }
    public MenuOpenMode OpenMode { get; set; } = MenuOpenMode.IFrame;
    public MenuAuthenticationMode AuthenticationMode { get; set; } = MenuAuthenticationMode.None;
    public int? ParentId { get; set; }
    public int Seq { get; set; }
    public bool IsPublic { get; set; }
    public bool IsDriver { get; set; }
    public bool IsSupplier { get; set; }
    public bool IsMarketing { get; set; }
    public bool IsRead { get; set; }
    public bool IsCreate { get; set; }
    public bool IsUpdate { get; set; }
    public bool IsDelete { get; set; }
    public bool IsImport { get; set; }
    public bool IsExport { get; set; }
    public List<MenuManagementMenuTreeResponse> Children { get; set; } = [];

    public static MenuManagementMenuTreeResponse From(Menu menu, List<MenuManagementMenuTreeResponse> children) => new()
    {
        Id = menu.Id,
        NameTh = menu.NameTh,
        NameEn = menu.NameEn,
        Endpoint = menu.Endpoint,
        MenuType = menu.MenuType,
        ExternalUrl = menu.ExternalUrl,
        TargetPath = menu.TargetPath,
        OpenMode = menu.OpenMode,
        AuthenticationMode = menu.AuthenticationMode,
        ParentId = menu.ParentId,
        Seq = menu.Seq,
        IsPublic = menu.IsPublic,
        IsDriver = menu.IsDriver,
        IsSupplier = menu.IsSupplier,
        IsMarketing = menu.IsMarketing,
        IsRead = menu.IsRead,
        IsCreate = menu.IsCreate,
        IsUpdate = menu.IsUpdate,
        IsDelete = menu.IsDelete,
        IsImport = menu.IsImport,
        IsExport = menu.IsExport,
        Children = children,
    };
}

public class UserMenuPermissionNodeDto
{
    public long MenuId { get; set; }
    public long? ParentId { get; set; }
    public string NameTh { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string? Endpoint { get; set; }
    public int Seq { get; set; }
    public bool IsPublic { get; set; }
    public bool IsDriver { get; set; }
    public bool IsSupplier { get; set; }
    public bool IsMarketing { get; set; }

    // Menu capabilities (whether the feature exists for this menu)
    public bool CanRead { get; set; }
    public bool CanCreate { get; set; }
    public bool CanUpdate { get; set; }
    public bool CanDelete { get; set; }
    public bool CanImport { get; set; }
    public bool CanExport { get; set; }

    // User's granted permissions
    public bool IsRead { get; set; }
    public bool IsCreate { get; set; }
    public bool IsUpdate { get; set; }
    public bool IsDelete { get; set; }
    public bool IsImport { get; set; }
    public bool IsExport { get; set; }

    public List<UserMenuPermissionNodeDto> Children { get; set; } = [];
}

public class UserMenuPermissionItemRequest
{
    public long MenuId { get; set; }
    public bool IsRead { get; set; }
    public bool IsCreate { get; set; }
    public bool IsUpdate { get; set; }
    public bool IsDelete { get; set; }
    public bool IsImport { get; set; }
    public bool IsExport { get; set; }
}

public class UpdateUserMenuPermissionsRequest
{
    public List<UserMenuPermissionItemRequest> Permissions { get; set; } = [];
}

public class UserNavMenuDto
{
    public long Id { get; set; }
    public long? ParentId { get; set; }
    public string NameTh { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string? Endpoint { get; set; }
    public int MenuType { get; set; } = 1;
    public string? ExternalUrl { get; set; }
    public string? TargetPath { get; set; }
    public int OpenMode { get; set; } = 1;
    public int Seq { get; set; }
    public bool IsRead { get; set; }
    public bool IsCreate { get; set; }
    public bool IsUpdate { get; set; }
    public bool IsDelete { get; set; }
    public bool IsImport { get; set; }
    public bool IsExport { get; set; }
    public List<UserNavMenuDto> Children { get; set; } = [];
}
