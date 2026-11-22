namespace TestingPlatform.Requests.Group;

using System.ComponentModel.DataAnnotations;
/// <summary>
/// Модель создания группы
/// </summary>
public class CreateGroupRequest
{
    /// <summary>
    /// Название группы
    /// </summary>
    [Required]
    public string Name { get; set; }
    
    /// <summary>
    /// Идентификатор направления
    /// </summary>
    public int DirectionId { get; set; }
    
    /// <summary>
    /// Идентификатор курса
    /// </summary>
    public int CourseId { get; set; }
    
    /// <summary>
    /// Идентификатор проекта
    /// </summary>
    public int ProjectId { get; set; }
}