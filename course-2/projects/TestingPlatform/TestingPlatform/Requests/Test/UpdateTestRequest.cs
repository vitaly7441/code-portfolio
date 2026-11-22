using System.ComponentModel.DataAnnotations;
using TestingPlatform.Domain.Enums;

namespace TestingPlatform.Requests.Test;

/// <summary>
/// Модель обновления теста
/// </summary>
public class UpdateTestRequest
{
    /// <summary>
    /// Идентификатор теста
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// Название
    /// </summary>
    [Required]
    public string Title { get; set; }
    /// <summary>
    /// Описание
    /// </summary>
    [Required]
    public string Description { get; set; }
    /// <summary>
    /// Возможность повтора
    /// </summary>
    public bool IsRepeatable { get; set; }
    /// <summary>
    /// Тип теста
    /// </summary>
    public TestType Type { get; set; }
    /// <summary>
    /// Тип вопроса
    /// </summary>
    public AnswerType AnswerType { get; set; }
    /// <summary>
    /// Время публикации для студентов
    /// </summary>
    [Required]
    public DateTimeOffset PublishedAt { get; set; }
    /// <summary>
    /// Срок
    /// </summary>
    [Required]
    public DateTimeOffset Deadline { get; set; }
    /// <summary>
    /// Длительность
    /// </summary>
    public int? DurationMinutes { get; set; }
    /// <summary>
    /// Публичность
    /// </summary>
    public bool IsPublic { get; set; }
    /// <summary>
    /// Проходной балл
    /// </summary>
    public int? PassingScore { get; set; }
    /// <summary>
    /// Попытки
    /// </summary>
    public int? MaxAttempts { get; set; }
}