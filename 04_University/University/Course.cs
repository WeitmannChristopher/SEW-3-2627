namespace University
{
    class Course
    {
        public string Title { get; }

        public string Description { get; }

        public float Credits { get; }

        private List<Student> students = new List<Student>();
        public int StudentCount
        {
            get { return students.Count; }
        }

        public void Register(Student student)
        {
            students.Add(student);
            student.RegisterFor(this);
        }

        public void Showstudents()
        {
            Console.WriteLine($"Students registered for {Title}:");
            for(int i = 0; i < students.Count; i++)
            {
                Console.WriteLine(students[i]);
            }
        }

        public Course(string title, string description, float credits)
        {
            Title = title;
            Description = description;
            Credits = credits;
        }      
        public override string ToString()
        {
            return $"Course {Title} - {Credits} Credits, Number of registered students: {students.Count}";
        }      
    }
}
