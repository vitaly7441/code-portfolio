using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Domain.Models;
using TestingPlatform.Requests.Answer;
using TestingPlatform.Responses.Answer;
using Microsoft.AspNetCore.Authorization;

namespace TestingPlatform.Controllers;

[ApiController]
[Authorize(Roles = "Manager")]
[Route("api/[controller]")]
public class AnswersController(IAnswerRepository answerRepository, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var answers = await answerRepository.GetAllAsync();
        return Ok(mapper.Map<IEnumerable<AnswerResponse>>(answers));
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var answer = await answerRepository.GetByIdAsync(id);
        return Ok(mapper.Map<AnswerResponse>(answer));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAnswerRequest request)
    {
        var id = await answerRepository.CreateAsync(mapper.Map<AnswerDto>(request));
        return StatusCode(StatusCodes.Status201Created, new{Id=id});
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromBody] UpdateAnswerRequest request)
    {
        await answerRepository.UpdateAsync(mapper.Map<AnswerDto>(request));
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await answerRepository.DeleteAsync(id);
        return NoContent();
    }
}