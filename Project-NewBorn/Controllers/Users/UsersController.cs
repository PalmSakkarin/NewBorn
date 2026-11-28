using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewBorn.Application.DTOs.Users;
using NewBorn.Application.Interfaces.Services.Users;

namespace Project_NewBorn.Controllers.Users;

[Authorize]
[Route("Users")]
public sealed class UsersController : Controller
{
    private readonly IUsersService _usersService;

    public UsersController(IUsersService usersService)
    {
        _usersService = usersService;
    }

    [HttpGet("")]
    public IActionResult Index() => View();

    [HttpGet("data")]
    public async Task<IActionResult> Data(string? q, CancellationToken cancellationToken)
        => Ok(await _usersService.SearchAsync(q, cancellationToken));

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] UserUpsertRequest request, CancellationToken cancellationToken)
    {
        if (request is null || !ModelState.IsValid)
        {
            return BadRequest(new { message = "กรุณาตรวจสอบข้อมูลผู้ใช้" });
        }

        var result = await _usersService.CreateAsync(request, User.Identity?.Name, cancellationToken);
        return result.Error is not null
            ? Conflict(new { message = result.Error })
            : Ok(result.User);
    }

    [HttpPut("{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, [FromBody] UserUpsertRequest request, CancellationToken cancellationToken)
    {
        if (request is null || !ModelState.IsValid)
        {
            return BadRequest(new { message = "กรุณาตรวจสอบข้อมูลผู้ใช้" });
        }

        var result = await _usersService.UpdateAsync(id, request, User.Identity?.Name, cancellationToken);
        if (result.User is null && result.Error is null)
        {
            return NotFound(new { message = "ไม่พบผู้ใช้" });
        }

        return result.Error is not null
            ? Conflict(new { message = result.Error })
            : Ok(result.User);
    }

    [HttpDelete("{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        => await _usersService.DeleteAsync(id, cancellationToken)
            ? NoContent()
            : NotFound(new { message = "ไม่พบผู้ใช้" });
}
