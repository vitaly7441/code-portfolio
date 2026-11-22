using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Domain.Models;

namespace TestingPlatform.Infrastructure.Repositories;

public class TestRepository(AppDbContext appDbContext, IMapper mapper) : ITestRepository
{
    public async Task<IEnumerable<TestDto>> GetAllAsync()
    {
        var test = await appDbContext.Tests
            .AsNoTracking()
            .ToListAsync();
        return mapper.Map<IEnumerable<TestDto>>(test);
    }

    public async Task<TestDto> GetByIdAsync(int id)
    {
        var test = await appDbContext.Tests
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);
        
        if  (test == null)
        {
            throw new Exception("Тест не найден.");
        }
        return mapper.Map<TestDto>(test);
    }

    public async Task<int> CreateAsync(TestDto testDto)
    {
        var test = mapper.Map<Test>(testDto);
        test.CreatedAt = DateTimeOffset.UtcNow;
        
        await  appDbContext.Tests.AddAsync(test);
        await appDbContext.SaveChangesAsync();
        
        return test.Id;
    }

    public async Task UpdateAsync(TestDto testDto)
    {
        var test = await appDbContext.Tests
            .FirstOrDefaultAsync(t => t.Id == testDto.Id);

        if (test == null)
            throw new Exception("Тест не найден");
        
        test.Title = testDto.Title;
        test.Description = testDto.Description;
        test.IsRepeatable = testDto.IsRepeatable;
        test.Type = testDto.Type;
        test.AnswerType = testDto.AnswerType;
        test.PublishedAt = testDto.PublishedAt;
        test.Deadline = testDto.Deadline;
        test.DurationMinutes = testDto.DurationMinutes;
        test.IsPublic = testDto.IsPublic;
        test.PassingScore = testDto.PassingScore;
        test.MaxAttempts = testDto.MaxAttempts;
        
        await appDbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var test = await appDbContext.Tests.FirstOrDefaultAsync(t => t.Id == id);
        
        if (test is null)
            throw new Exception("Тест не найден.");
        
        appDbContext.Tests.Remove(test);
        await appDbContext.SaveChangesAsync();
    }
}