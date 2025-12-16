using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentCrudJWT.Data;
using StudentCrudJWT.Models;
using StudentCrudJWT.DTOs;
using System.Security.Claims;
using StudentCrudJWT.Extensions;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class StudentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public StudentsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentResponseDto>>> GetStudents()
    {
        var students = await _context.Students
            .Include(s => s.CreatedByUser)
            .Select(s => new StudentResponseDto
            {
                Id = s.Id,
                FirstName = s.FirstName,
                LastName = s.LastName,
                CreatedByUserName = s.CreatedByUser.Name
            })
            .ToListAsync();

        return Ok(students);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<StudentResponseDto>> GetStudent(int id)
    {
        var student = await _context.Students
            .Include(s => s.CreatedByUser)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null)
        {
            return NotFound();
        }

        var response = new StudentResponseDto
        {
            Id = student.Id,
            FirstName = student.FirstName,
            LastName = student.LastName,
            CreatedByUserName = student.CreatedByUser.Name
        };

        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<StudentResponseDto>> PostStudent(StudentInputDto inputDto)
    {
        int createdByUserId;
        try
        {
            createdByUserId = User.GetUserId();
        }
        catch (InvalidOperationException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }

        var student = new Student
        {
            FirstName = inputDto.FirstName,
            LastName = inputDto.LastName,
            CreatedByUserId = createdByUserId
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        var creator = await _context.Users.FindAsync(createdByUserId);

        var response = new StudentResponseDto
        {
            Id = student.Id,
            FirstName = student.FirstName,
            LastName = student.LastName,
            CreatedByUserName = creator?.Name ?? "Unknown"
        };

        return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, response);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutStudent(int id, StudentInputDto inputDto)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null)
        {
            return NotFound();
        }

        student.FirstName = inputDto.FirstName;
        student.LastName = inputDto.LastName;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Students.Any(e => e.Id == id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null)
        {
            return NotFound();
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}