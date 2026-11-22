namespace TestingPlatform.Responses.Answer;

/// <summary>
/// Модель ответа
/// </summary>
public class AnswerResponse
{
    /// <summary>
    /// Идентификатор ответа
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// Текст ответа
    /// </summary>
    public string Text { get; set; }
    /// <summary>
    /// Правильность ответа
    /// </summary>
    public bool IsCorrect { get; set; }
    /// <summary>
    /// Идентификатор вопроса
    /// </summary>
    public int QuestionId { get; set; }
}