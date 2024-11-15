namespace ShieldAuth.Services;

public interface IPermissionService
{
    Task<bool> HasPermissionAsync(int userId, string resource, string action);
    Task AssignPermissionAsync(int userId, int permissionId);
    Task RevokePermissionAsync(int userId, int permissionId);
}
