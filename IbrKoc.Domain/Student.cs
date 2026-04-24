namespace IbrKoc.Domain
{
    public class Student
    {
        private static int _staticId = 0;
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Student(string firstName, string lastName)
        {
            Id = _staticId++;
            FirstName = firstName;
            LastName = lastName;
        }
        public Student()
        {
            Id = _staticId++;
            FirstName = "John";
            LastName = "Doe";
        }
        public override string ToString()
        {
            return $"{FirstName} {LastName}";
        }
    }
}