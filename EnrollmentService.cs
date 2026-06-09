using System;

public class EnrollmentService
{
    public EnrollmentRecord ProcessRegistration(Student? student, Course? course)
    {
        // Fail-fast infrastructure guards
        if (student is null) throw new ArgumentNullException(nameof(student));
        if (course is null) throw new ArgumentNullException(nameof(course));

        // Exercise 7: Upgrade capacity enforcement to throw specific Domain Custom Exception
        if (course.EnrolledCount >= course.Capacity)
            throw new CapacityReachedException(course.Code);
        string standing = student.GPA switch
        {
            >= 3.5m => "Honors",
            >= 2.5m => "Good Standing",
            _ => "Academic Warning"
        };

        Console.WriteLine($"  [Engine] {student.Name} is in {standing}.");
        return new EnrollmentRecord(student.Id, course.Code, DateTime.UtcNow);
    }
}