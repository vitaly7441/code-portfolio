using TestingPlatform.Application.Dtos;

namespace TestingPlatform.Application.Interfaces;


public interface ITestRepository
{
    /// <summary>
    /// Получить список тестов
    /// </summary>
    /// <returns>Список студентов</returns>
    Task<IEnumerable<TestDto>> GetAllAsync();

    /// <summary>
    /// Получить тест по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор теста.</param>
    /// <returns>Тест.</returns>
    Task<TestDto> GetByIdAsync(int id);

    /// <summary>
    /// Добавить новоый тест.
    /// </summary>
    /// <param name="studentDto">Модель создания нового теста.</param>
    /// <returns>Идентификатор нового теста.</returns>
    Task<int> CreateAsync(TestDto testDto);

    /// <summary>
    /// Обновить информацию о тесте.
    /// </summary>
    /// <param name="testDto">Модель обновления теста.</param>
    Task UpdateAsync(TestDto testDto);

    /// <summary>
    /// Удалить тест.
    /// </summary>
    /// <param name="id">Идентификатор теста.</param>
    Task DeleteAsync(int id);
}