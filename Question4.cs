namespace LinqExamples
{
    public class Question4
    {
        public static void Solution()
        {
            // Example 4: Students and their grades
            var students = new List<Student>
            {
                new Student { StudentId = 1, Name = "Ali" },
                new Student { StudentId = 2, Name = "Sara" },

            };

            var grades = new List<Grade>
            {
                new Grade { StudentId = 1, Score = 85 },
                new Grade { StudentId = 2, Score = 92 }
            };
            var queryStudents = students.Join(grades, s => s.StudentId, g => g.StudentId, (s, g) => new { s.Name, g.Score });


            foreach (var student in queryStudents)
            {
                Console.WriteLine($"Student Name = {student.Name}, Score = {student.Score}");
            }


        }
    }

    public class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
    }

    public class  Grade
    {
        public int StudentId { get; set; }
        public double Score { get; set; }
    }

}
