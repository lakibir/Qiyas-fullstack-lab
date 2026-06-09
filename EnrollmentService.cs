using System;

public class EnrollmentService
{
    public EnrollmentRecord ProcessRegistration(Student? student, Course? course)
    {
        if (student is null) 
            throw new ArgumentNullException(nameof(student)); 
            
        if (course is null) 
            throw new ArgumentNullException(nameof(course)); 

        if (course.Capacity <= 0)
            throw new ArgumentException("Course capacity must be greater than zero.", nameof(course));

        if (course.EnrolledCount >= course.Capacity)
            throw new InvalidOperationException("System constraint: The course is full."); 

        string standing = student.GPA switch
        {
            >= 3.5m => "Honors", 
            >= 2.5m => "Good Standing", 
            _ => "Academic Warning" 
        };

        Console.WriteLine($"{student.Name} is in {standing} standing."); 

        return new EnrollmentRecord(student.Id, course.Code, DateTime.UtcNow); 
    }
}