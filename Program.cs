Console.WriteLine("=== EXERCISE 1: NULL SAFETY ===");

string? region = null;

string? upperRegion = region?.ToUpper();
Console.WriteLine($"Region (conditional): {upperRegion}");

string displayRegion = region ?? "Unassigned";
Console.WriteLine($"Region (coalesced): {displayRegion}");

region ??= "Addis Ababa";
Console.WriteLine($"Region (assigned): {region}");

string studentName = "Abeba";
string studentId = "STU-001";
int enrollmentCount = 3;
decimal grantAmount = 1999.99m;
DateTime enrolledAt = DateTime.UtcNow;
string? campusRegion = null;

Console.WriteLine($"Student: {studentName} ({studentId})");
Console.WriteLine($"Courses: {enrollmentCount}");
Console.WriteLine($"Grant: {grantAmount:F2}");
Console.WriteLine($"Enrolled: {enrolledAt:yyyy-MM-dd}");
Console.WriteLine($"Campus: {campusRegion ?? "Not assigned"}");
Console.WriteLine();


Console.WriteLine("=== EXERCISE 2: PRIMITIVE TYPES ===");

double legacyGrantPerStudent = 1999.99;
double legacyTotalAllocation = legacyGrantPerStudent * 100_000;
Console.WriteLine($"Total allocated (double): {legacyTotalAllocation:R}");

decimal grantPerStudent = 1999.99m;
decimal totalAllocation = grantPerStudent * 100_000m;
Console.WriteLine($"Total allocated (decimal): {totalAllocation}");
Console.WriteLine($"Total allocated (formatted): {totalAllocation:F2}");
Console.WriteLine();


Console.WriteLine("=== EXERCISE 3: RECORDS AND ENCAPSULATION ===");

var enrollment = new EnrollmentRecord("STU-001", "CS-401", DateTime.UtcNow);
Console.WriteLine($"Original Record: {enrollment}");

var corrected = enrollment with { CourseCode = "CS-402" };
Console.WriteLine($"Mutated Record:  {corrected}");

var duplicate = new EnrollmentRecord("STU-001", "CS-401", enrollment.EnrolledAt);
Console.WriteLine($"Same data match validation? {enrollment == duplicate}");
Console.WriteLine();


Console.WriteLine("=== EXERCISE 3 CONTINUED: SETTER VALIDATIONS ===");

var course = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 };
Console.WriteLine($"Course: {course.Title} (Capacity: {course.Capacity})");

try
{
    course.Capacity = -5;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Caught Expected Error: {ex.Message}");
}

try
{
    var invalidStudent = new Student { Id = "S2", Name = "Abeba", Age = 12, GPA = 3.8m };
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Caught Expected Error: {ex.Message}");
}
Console.WriteLine();


Console.WriteLine("=== EXERCISE 3B: INTERFACE CONTRACT WIRE ===");

IGradable[] cohortAssessments = [
    new Quiz { Title = "C# Basics", CorrectAnswers = 18, TotalQuestions = 20 },
    new LabAssignment { Title = "Registration API", FunctionalityScore = 90m, CodeQualityScore = 85m }
];

PrintGradeReport(cohortAssessments);

void PrintGradeReport(IEnumerable<IGradable> assessments)
{
    Console.WriteLine("--- Grade Report ---");
    foreach (var item in assessments)
    {
        Console.WriteLine($"{item.Title}: {item.CalculateGrade():F2}%");
    }
}