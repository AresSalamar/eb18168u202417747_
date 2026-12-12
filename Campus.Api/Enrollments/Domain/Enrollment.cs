using System.Text.RegularExpressions;

namespace Campus.Api.Enrollments.Domain;

public class Enrollment
{
    public int Id { get; private set; }
    public int CourseId { get; private set; }
    public string StudentCode { get; private set; }

    public Enrollment(int courseId, string studentCode)
    {
        if (courseId <= 0)
            throw new ArgumentException("El curso debe tener un id positivo.");
        if (!Regex.IsMatch(studentCode, @"\A[uU][0-9]{9}\z"))
            throw new ArgumentException("Usa la letra u seguida de nueve dígitos.");
        CourseId = courseId;
        StudentCode = studentCode.ToLowerInvariant();
    }
}
