using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== EXERCISE 6: ASYNC/AWAIT & THREAD POOL EFFICIENCY ===\n");

        var sw = Stopwatch.StartNew();
        for (int i = 0; i < 5; i++)
        {
            Thread.Sleep(300);
        }
        Console.WriteLine($"Blocking sequential: {sw.ElapsedMilliseconds}ms");

        sw.Restart();
        for (int i = 0; i < 5; i++)
        {
            await Task.Delay(300);
        }
        Console.WriteLine($"Async sequential:    {sw.ElapsedMilliseconds}ms");

        sw.Restart();
        var benchmarks = Enumerable.Range(0, 5).Select(_ => Task.Delay(300));
        await Task.WhenAll(benchmarks);
        Console.WriteLine($"Async parallel:      {sw.ElapsedMilliseconds}ms\n");

        // Parallel load simulation
        sw.Restart();
        string[] studentIds = new[] { "S1", "S2", "S3", "S4", "S5" };
        string[] courseCodes = new[] { "CRS-101", "CRS-201", "CRS-301" };

        var studentTasks = studentIds.Select(id => FetchStudentAsync(id));
        var courseTasks = courseCodes.Select(code => FetchCourseAsync(code));

        Student[] students = await Task.WhenAll(studentTasks);
        Course[] courses = await Task.WhenAll(courseTasks);

        Console.WriteLine($"\nLoaded {students.Length} students and {courses.Length} courses in {sw.ElapsedMilliseconds}ms");

        // Enrollment run
        Console.WriteLine("\nExecuting Registration Batch Processing...");
        var enrollCourse = new Course { Code = "CRS-101", Title = "C# Mastery", Capacity = 2 };
        var enrollService = new EnrollmentService();
        var enrollments = new List<EnrollmentRecord>();
        var failures = new List<string>();

        foreach (var student in students)
        {
            try
            {
                var record = enrollService.ProcessRegistration(student, enrollCourse);
                enrollCourse.EnrolledCount++;
                enrollments.Add(record);
                Console.WriteLine($"  -> Enrolled successfully: {student.Name}");
            }
            catch (CapacityReachedException ex)
            {
                failures.Add($"{student.Name}: {ex.Message}");
                Console.WriteLine($"  X Rejected: {student.Name} - {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                failures.Add($"{student.Name}: {ex.Message}");
                Console.WriteLine($"  X Rejected: {student.Name} - {ex.Message}");
            }
        }

        // Isolated test
        try
        {
            var overflowCourse = new Course { Code = "CRS-999", Title = "Overflow Test", Capacity = 1 };
            overflowCourse.EnrolledCount = 1; // mark as full to trigger CapacityReachedException from the service
            enrollService.ProcessRegistration(new Student { Id = "S99", Name = "Test", Age = 20, GPA = 3.0m }, overflowCourse);
        }
        catch (CapacityReachedException ex)
        {
            Console.WriteLine("\n[Isolated Test] Specific Domain Exception Verifier:");
            Console.WriteLine($"  Course Faulted: {ex.CourseCode}");
            Console.WriteLine($"  Message:        {ex.Message}");
        }

        sw.Stop();
        decimal classAverage = students.Length > 0 ? students.Average(s => s.GPA) : 0m;

        Console.WriteLine("\n========== ENROLLMENT SUMMARY ==========");
        Console.WriteLine($"Total students loaded:   {students.Length}");
        Console.WriteLine($"Successful enrollments:  {enrollments.Count}");
        Console.WriteLine($"Failed enrollments:      {failures.Count}");
        Console.WriteLine($"Class average GPA:       {classAverage:F2}");
        Console.WriteLine($"Total elapsed time:      {sw.ElapsedMilliseconds}ms");

        if (failures.Count > 0)
        {
            Console.WriteLine("\n--- Failure Details ---");
            foreach (var failure in failures)
            {
                Console.WriteLine($"  {failure}");
            }
        }
        Console.WriteLine("========================================");
    }

    // Simulated remote DB tasks
    static async Task<Student> FetchStudentAsync(string id)
    {
        Console.WriteLine($"  [DB Student] Initiating Fetch for {id}...");
        await Task.Delay(300);
        return new Student
        {
            Id = id,
            Name = $"Student-{id}",
            Age = 20,
            GPA = id switch
            {
                "S1" => 3.8m,
                "S2" => 2.4m,
                "S3" => 3.5m,
                "S4" => 1.9m,
                "S5" => 3.2m,
                _ => 2.5m
            }
        };
    }

    static async Task<Course> FetchCourseAsync(string code)
    {
        Console.WriteLine($"  [DB Course]  Initiating Fetch for {code}...");
        await Task.Delay(200);
        return new Course
        {
            Code = code,
            Title = $"Course-{code}",
            Capacity = code switch
            {
                "CRS-101" => 2,
                "CRS-201" => 30,
                "CRS-301" => 15,
                _ => 25
            }
        };
    }
}