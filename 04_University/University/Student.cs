namespace University
{
    class Student
    {
        public string Name { get; }
        public long Number { get; }

        public List<Course> courses = new List<Course>();

        public Student(string name, long number)
        {
            Name = name;
            if (number > 9999999999)
            {
                throw new ArgumentException("Invalid Student Number! Must not be larger than 9999999999 !");
            }
            Number = number;
        }
        public void RegisterFor(Course course)
        {
            if (!courses.Contains(course))
            {
                courses.Add(course);
            }
        }

        public override string ToString()
        {
            return $"Student {Name} (Number: {Number})";
        }
    }
}
