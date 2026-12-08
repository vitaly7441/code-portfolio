using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Requests.Test;
using TestingPlatform.Responses.Test;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace TestingPlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestsController(ITestRepository testRepository, IMapper mapper) : ControllerBase
{
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAll(
        [FromQuery] bool? isPublic,
        [FromQuery] List<int> groupIds,
        [FromQuery] List<int> studentIds)
    {
        var tests = await testRepository.GetAllAsync(
            isPublic,
            groupIds ?? new List<int>(),
            studentIds ?? new List<int>());

        return Ok(mapper.Map<IEnumerable<TestResponse>>(tests));
    }
    
    [HttpGet("student/{studentId:int}")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> GetAllForStudent(int studentId)
    {
        var tests = await testRepository.GetAllForStudent(studentId);
        return Ok(mapper.Map<IEnumerable<TestResponse>>(tests));
    }
    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<IActionResult> GetById(int id)
    {
        var test = await testRepository.GetByIdAsync(id);
        return Ok(mapper.Map<TestResponse>(test));
    }

    [HttpPost]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Create([FromBody] CreateTestRequest request)
    {
        var id = await testRepository.CreateAsync(mapper.Map<TestDto>(request));
        return StatusCode(StatusCodes.Status201Created, new { Id = id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Update([FromBody] UpdateTestRequest request)
    {
        await testRepository.UpdateAsync(mapper.Map<TestDto>(request));
        return NoContent();
    }
    
    [HttpGet("manage")]
    [Authorize(Roles = "Manager")]
    [ProducesResponseType(typeof(IEnumerable<TestResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTestsForManager([FromQuery] bool? isPublic, [FromQuery] List<int> groupIds, [FromQuery] List<int> studentIds)
    {
        var userId = HttpContext.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        var tests = await testRepository.GetAllAsync(isPublic, groupIds, studentIds);

        return Ok(mapper.Map<IEnumerable<TestResponse>>(tests));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Delete(int id)
    {
        await testRepository.DeleteAsync(id);
        return NoContent();
    }
}