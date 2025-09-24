using Microsoft.AspNetCore.Mvc;
using WebApi.Services;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RbacController : Controller
{
    private IRbacService _service;

    public RbacController(IRbacService service)
    {
        _service = service;
    }
    
    [HttpPost("role-to-user")]
    public async Task<IActionResult> AssignRoleToUser(string userId, string roleId)
    {
        await _service.AssignRoleToUserAsync(userId, roleId);
        return Ok();
    }
    
    [HttpPost("permission-to-role")]
    public async Task<IActionResult> AssignPermissionToRole(string roleId, string permissionId)
    {
        await _service.AssignPermissionToRoleAsync(roleId, permissionId);
        return Ok();
    }
}