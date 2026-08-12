using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using OtechFlow.Models;

namespace OtechFlow.Services;

public class CurrentUserService
{
    private readonly AuthenticationStateProvider _authStateProvider;

    public CurrentUserService(AuthenticationStateProvider authStateProvider)
    {
        _authStateProvider = authStateProvider;
    }

    // ServerAuthenticationStateProvider (Blazor Server default) caches the auth state
    // from the initial circuit HTTP context, so this task is always already completed.
    private ClaimsPrincipal GetUser()
    {
        var task = _authStateProvider.GetAuthenticationStateAsync();
        return task.IsCompletedSuccessfully
            ? task.Result.User
            : new ClaimsPrincipal(new ClaimsIdentity());
    }

    public bool IsAuthenticated => GetUser().Identity?.IsAuthenticated ?? false;

    public int? UserId
    {
        get
        {
            var val = GetUser().FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(val, out var id) ? id : null;
        }
    }

    public string UserName => GetUser().FindFirstValue(ClaimTypes.Name) ?? "Unknown";
    public string Email    => GetUser().FindFirstValue(ClaimTypes.Email) ?? "";
    public string Role     => GetUser().FindFirstValue(ClaimTypes.Role)  ?? "";

    public int? DepartmentId
    {
        get
        {
            var val = GetUser().FindFirstValue("DepartmentId");
            return int.TryParse(val, out var id) ? id : null;
        }
    }

    public bool IsAdmin    => Role == UserRoles.Admin;
    public bool IsManager  => Role is UserRoles.DepartmentManager or UserRoles.Admin;
    public bool IsApprover => Role is UserRoles.Approver or UserRoles.DepartmentManager or UserRoles.Admin;
    public bool IsRequester => Role == UserRoles.Requester;
}
