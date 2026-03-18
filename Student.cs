namespace Bai18
{
    internal class Student
    {
        public string Name { get; set; }
        public double Score { get; set; }
        public Student() { }

        public Student(string name, double score)
        {
            Name = name;
            Score = score;
        }
    }
}
