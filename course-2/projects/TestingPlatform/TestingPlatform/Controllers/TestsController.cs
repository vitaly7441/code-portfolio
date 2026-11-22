using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Requests.Test;
using TestingPlatform.Responses.Test;

namespace TestingPlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestsController(ITestRepository testRepository, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var test = await testRepository.GetAllAsync();
        return Ok(mapper.Map<IEnumerable<TestResponse>>(test));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTestById(int id)
    {
        var test = await testRepository.GetByIdAsync(id);
        return Ok(mapper.Map<TestResponse>(test));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTestRequest request)
    {
        var id = await testRepository.CreateAsync(mapper.Map<TestDto>(request));
        return StatusCode(StatusCodes.Status201Created, new {Id=id});
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromBody] UpdateTestRequest request)
    {
        await testRepository.UpdateAsync(mapper.Map<TestDto>(request));
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await testRepository.DeleteAsync(id);
        return NoContent();
    }
}