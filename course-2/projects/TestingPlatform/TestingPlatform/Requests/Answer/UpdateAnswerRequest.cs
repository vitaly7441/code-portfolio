using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.Requests.Answer;

/// <summary>
/// Модель обновления ответа
/// </summary>
public class UpdateAnswerRequest
{
    /// <summary>
    /// Идентификатор ответа
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// Текст ответа
    /// </summary>
    [Required]
    public string Text { get; set; }
    /// <summary>
    /// Правильность ответа
    /// </summary>
    [Required]
    public bool IsCorrect { get; set; }
    /// <summary>
    /// Идентификатор вопроса
    /// </summary>
    [Required]
    public int QuestionId { get; set; }
}