namespace CollegeApp.Models
{
    public static class CollegeRepository
    {
        public static List<Student> Students { get; set; } = new List<Student>()
            {
                new Student
                {
                    Id = 1,
                    StudentName = "Naresh",
                    Email = "naresh@gmail.com",
                    Address = "Hyd, INDIA"
                },
                new Student
                {
                    Id = 2,
                    StudentName = "Remo",
                    Email = "remo@gmail.com",
                    Address = "Bangalore, INDIA"
                }
            }; 
    }
}
