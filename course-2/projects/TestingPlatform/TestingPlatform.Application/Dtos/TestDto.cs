// using TestingPlatform.Domain.Enums;
//
// namespace TestingPlatform.Application.Dtos;
//
// public class TestDto
// {
//     public int Id { get; set; }
//
//     public string Title { get; set; }
//
//     public string Description { get; set; }
//
//     public bool IsRepeatable { get; set; } = false;
//
//     public TestType Type { get; set; }
//
//     public AnswerType AnswerType { get; set; }
//
//     public DateTimeOffset CreatedAt { get; set; }
//
//     public DateTimeOffset PublishedAt { get; set; }
//
//     public DateTimeOffset Deadline { get; set; }
//
//     public int? DurationMinutes { get; set; }
//
//     public bool IsPublic { get; set; } = false;
//
//     public int? PassingScore { get; set; }
//
//     public int? MaxAttempts { get; set; }
//
//     public List<Question> Questions { get; set; }
//
//     public List<TestStudent> TestStudents { get; set; } = new List<TestStudent>();
//
//     public List<TestProject> TestProjects { get; set; } = new List<TestProject>();
//
//     public List<Course> Courses { get; set; } = new();
//
//     public List<TestCourse> TestCourses { get; set; } = new List<TestCourse>();
//
//     public List<TestGroup> TestGroups { get; set; } = new List<TestGroup>();
//
//     public List<TestDirection> TestDirections { get; set; } = new List<TestDirection>();
// }