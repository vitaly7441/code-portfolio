using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Requests.Question;
using TestingPlatform.Responses.Question;
using Microsoft.AspNetCore.Authorization;

namespace TestingPlatform.Controllers;

[ApiController]
[Authorize(Roles = "Manager")]
[Route("api/[controller]")]
public class QuestionsController(IQuestionRepository questionRepository, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var questions = await questionRepository.GetAllAsync();
        return Ok(mapper.Map<IEnumerable<QuestionResponse>>(questions));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var question = await questionRepository.GetByIdAsync(id);
        return Ok(mapper.Map<QuestionResponse>(question));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateQuestionRequest request)
    {
        var id = await questionRepository.CreateAsync(mapper.Map<QuestionDto>(request));
        return StatusCode(StatusCodes.Status201Created, new { Id = id });
    }
    
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromBody] UpdateQuestionRequest request)
    {
        await questionRepository.UpdateAsync(mapper.Map<QuestionDto>(request));
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await questionRepository.DeleteAsync(id);
        return NoContent();
    }
}