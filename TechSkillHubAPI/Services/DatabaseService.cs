using TechSkillHubAPI.Models;

namespace TechSkillHubAPI.Services
{
    public class DatabaseService
    {
        public List<User> Users { get; set; } = new();
        public List<Course> Courses { get; set; } = new();
        public List<Lesson> Lessons { get; set; } = new();
        public List<Enrollment> Enrollments { get; set; } = new();
        public List<Review> Reviews { get; set; } = new();

        public DatabaseService()
        {
            SeedData();
        }

        private void SeedData()
        {
            // ===== CREATE 15 INSTRUCTORS =====
            var instructorIds = new List<Guid>();
            var instructorData = new[]
            {
                new { FirstName = "John", LastName = "Doe", Email = "john.doe@instructor.com", Bio = "Senior Software Engineer with 10+ years experience in C# and .NET", Expertise = "C#, ASP.NET, Azure, Microservices", Img = 12 },
                new { FirstName = "Sarah", LastName = "Johnson", Email = "sarah.johnson@instructor.com", Bio = "Full-stack developer and technical trainer specializing in web technologies", Expertise = "JavaScript, React, Node.js, SQL", Img = 47 },
                new { FirstName = "Michael", LastName = "Chen", Email = "michael.chen@instructor.com", Bio = "Mobile app developer with expertise in cross-platform development", Expertise = "Flutter, Dart, React Native, iOS", Img = 33 },
                new { FirstName = "Emily", LastName = "Rodriguez", Email = "emily.rodriguez@instructor.com", Bio = "Data Science expert and Machine Learning specialist", Expertise = "Python, TensorFlow, Data Analysis, AI", Img = 44 },
                new { FirstName = "David", LastName = "Wilson", Email = "david.wilson@instructor.com", Bio = "Cloud architect with AWS and Azure certifications", Expertise = "AWS, Azure, DevOps, Docker, Kubernetes", Img = 51 },
                new { FirstName = "Lisa", LastName = "Anderson", Email = "lisa.anderson@instructor.com", Bio = "UX/UI designer turned instructor with 8 years experience", Expertise = "Figma, Adobe XD, Design Systems, UX Research", Img = 9 },
                new { FirstName = "James", LastName = "Taylor", Email = "james.taylor@instructor.com", Bio = "Cybersecurity professional and ethical hacker", Expertise = "Security, Penetration Testing, Network Security", Img = 68 },
                new { FirstName = "Maria", LastName = "Garcia", Email = "maria.garcia@instructor.com", Bio = "Database expert specializing in SQL and NoSQL solutions", Expertise = "SQL Server, MongoDB, PostgreSQL, Database Design", Img = 23 },
                new { FirstName = "Robert", LastName = "Lee", Email = "robert.lee@instructor.com", Bio = "Game developer with Unity and Unreal Engine experience", Expertise = "Unity, C#, Game Design, 3D Modeling", Img = 70 },
                new { FirstName = "Jennifer", LastName = "White", Email = "jennifer.white@instructor.com", Bio = "Frontend specialist focusing on modern frameworks", Expertise = "Vue.js, Angular, TypeScript, CSS", Img = 32 },
                new { FirstName = "Daniel", LastName = "Brown", Email = "daniel.brown@instructor.com", Bio = "Backend engineer with microservices architecture expertise", Expertise = "Java, Spring Boot, Microservices, REST APIs", Img = 15 },
                new { FirstName = "Amanda", LastName = "Martinez", Email = "amanda.martinez@instructor.com", Bio = "Blockchain developer and cryptocurrency expert", Expertise = "Solidity, Ethereum, Smart Contracts, Web3", Img = 48 },
                new { FirstName = "Kevin", LastName = "Thomas", Email = "kevin.thomas@instructor.com", Bio = "iOS developer with 12 years of experience", Expertise = "Swift, SwiftUI, iOS SDK, App Store", Img = 56 },
                new { FirstName = "Rachel", LastName = "Harris", Email = "rachel.harris@instructor.com", Bio = "AI researcher and deep learning practitioner", Expertise = "PyTorch, Neural Networks, Computer Vision", Img = 41 },
                new { FirstName = "Christopher", LastName = "Clark", Email = "christopher.clark@instructor.com", Bio = "DevOps engineer and CI/CD specialist", Expertise = "Jenkins, GitLab CI, Terraform, Ansible", Img = 60 }
            };

            foreach (var instructor in instructorData)
            {
                var id = Guid.NewGuid();
                instructorIds.Add(id);
                Users.Add(new User
                {
                    Id = id,
                    Email = instructor.Email,
                    Password = BCrypt.Net.BCrypt.HashPassword("instructor123"),
                    FirstName = instructor.FirstName,
                    LastName = instructor.LastName,
                    Role = "Instructor",
                    Bio = instructor.Bio,
                    Expertise = instructor.Expertise,
                    ProfileImage = $"https://i.pravatar.cc/150?img={instructor.Img}",
                    CreatedAt = DateTime.UtcNow.AddMonths(-new Random().Next(1, 24))
                });
            }

            // ===== CREATE 15 STUDENTS =====
            var studentIds = new List<Guid>();
            var studentData = new[]
            {
                new { FirstName = "Alice", LastName = "Williams", Email = "alice@student.com", Img = 5 },
                new { FirstName = "Bob", LastName = "Martinez", Email = "bob@student.com", Img = 33 },
                new { FirstName = "Carlos", LastName = "Sanchez", Email = "carlos@student.com", Img = 14 },
                new { FirstName = "Diana", LastName = "Kim", Email = "diana@student.com", Img = 27 },
                new { FirstName = "Edward", LastName = "Jones", Email = "edward@student.com", Img = 52 },
                new { FirstName = "Fiona", LastName = "Patel", Email = "fiona@student.com", Img = 10 },
                new { FirstName = "George", LastName = "Nelson", Email = "george@student.com", Img = 65 },
                new { FirstName = "Hannah", LastName = "Cooper", Email = "hannah@student.com", Img = 20 },
                new { FirstName = "Isaac", LastName = "Murphy", Email = "isaac@student.com", Img = 58 },
                new { FirstName = "Julia", LastName = "Rivera", Email = "julia@student.com", Img = 16 },
                new { FirstName = "Kevin", LastName = "Foster", Email = "kevin@student.com", Img = 71 },
                new { FirstName = "Laura", LastName = "Bennett", Email = "laura@student.com", Img = 38 },
                new { FirstName = "Marcus", LastName = "Reed", Email = "marcus@student.com", Img = 59 },
                new { FirstName = "Nina", LastName = "Collins", Email = "nina@student.com", Img = 24 },
                new { FirstName = "Oliver", LastName = "Hughes", Email = "oliver@student.com", Img = 67 }
            };

            foreach (var student in studentData)
            {
                var id = Guid.NewGuid();
                studentIds.Add(id);
                Users.Add(new User
                {
                    Id = id,
                    Email = student.Email,
                    Password = BCrypt.Net.BCrypt.HashPassword("student123"),
                    FirstName = student.FirstName,
                    LastName = student.LastName,
                    Role = "Student",
                    ProfileImage = $"https://i.pravatar.cc/150?img={student.Img}",
                    CreatedAt = DateTime.UtcNow.AddMonths(-new Random().Next(1, 12))
                });
            }

            // ===== CREATE 15 COURSES =====
            var courseIds = new List<Guid>();
            var courseData = new[]
            {
                new { Title = "Complete C# Masterclass", Description = "Learn C# from beginner to advanced with hands-on projects and real-world examples.", Category = "Programming", Level = "Beginner", Price = 59.99m, Duration = 40, InstructorIndex = 0, Students = 125, Color = "667eea" },
                new { Title = "ASP.NET Core Web API Development", Description = "Build professional RESTful APIs using ASP.NET Core, Entity Framework, and best practices.", Category = "Web Development", Level = "Intermediate", Price = 79.99m, Duration = 35, InstructorIndex = 0, Students = 89, Color = "764ba2" },
                new { Title = "Modern JavaScript & React", Description = "Master modern JavaScript ES6+ and build dynamic web applications with React.", Category = "Web Development", Level = "Intermediate", Price = 69.99m, Duration = 45, InstructorIndex = 1, Students = 203, Color = "f093fb" },
                new { Title = "Flutter Mobile App Development", Description = "Create beautiful cross-platform mobile apps with Flutter and Dart.", Category = "Mobile Development", Level = "Intermediate", Price = 74.99m, Duration = 50, InstructorIndex = 2, Students = 156, Color = "4facfe" },
                new { Title = "Python for Data Science", Description = "Complete data science bootcamp covering NumPy, Pandas, Matplotlib, and Machine Learning.", Category = "Data Science", Level = "Beginner", Price = 84.99m, Duration = 60, InstructorIndex = 3, Students = 312, Color = "43e97b" },
                new { Title = "AWS Cloud Practitioner", Description = "Master Amazon Web Services and prepare for AWS certification.", Category = "Cloud Computing", Level = "Intermediate", Price = 99.99m, Duration = 42, InstructorIndex = 4, Students = 178, Color = "fa709a" },
                new { Title = "UI/UX Design Fundamentals", Description = "Learn design principles, user research, wireframing, and prototyping.", Category = "Design", Level = "Beginner", Price = 54.99m, Duration = 30, InstructorIndex = 5, Students = 234, Color = "fee140" },
                new { Title = "Ethical Hacking & Penetration Testing", Description = "Learn cybersecurity, ethical hacking, and penetration testing techniques.", Category = "Cybersecurity", Level = "Advanced", Price = 109.99m, Duration = 55, InstructorIndex = 6, Students = 92, Color = "30cfd0" },
                new { Title = "SQL Database Design & Management", Description = "Master SQL queries, database design, optimization, and administration.", Category = "Database", Level = "Intermediate", Price = 64.99m, Duration = 38, InstructorIndex = 7, Students = 167, Color = "a8edea" },
                new { Title = "Unity Game Development", Description = "Create 2D and 3D games using Unity engine and C# scripting.", Category = "Game Development", Level = "Intermediate", Price = 89.99m, Duration = 65, InstructorIndex = 8, Students = 198, Color = "ff9a9e" },
                new { Title = "Vue.js Complete Guide", Description = "Build modern web applications with Vue.js 3 and the Composition API.", Category = "Web Development", Level = "Intermediate", Price = 69.99m, Duration = 40, InstructorIndex = 9, Students = 145, Color = "fbc2eb" },
                new { Title = "Microservices with Spring Boot", Description = "Design and implement microservices architecture using Spring Boot and Spring Cloud.", Category = "Backend Development", Level = "Advanced", Price = 94.99m, Duration = 48, InstructorIndex = 10, Students = 112, Color = "a1c4fd" },
                new { Title = "Blockchain & Smart Contracts", Description = "Learn blockchain technology, Solidity programming, and build DApps.", Category = "Blockchain", Level = "Advanced", Price = 119.99m, Duration = 52, InstructorIndex = 11, Students = 87, Color = "ffecd2" },
                new { Title = "iOS App Development with Swift", Description = "Build native iOS applications using Swift, SwiftUI, and iOS SDK.", Category = "Mobile Development", Level = "Intermediate", Price = 79.99m, Duration = 50, InstructorIndex = 12, Students = 176, Color = "667eea" },
                new { Title = "Deep Learning with PyTorch", Description = "Master neural networks, CNNs, RNNs, and build AI applications.", Category = "Artificial Intelligence", Level = "Advanced", Price = 129.99m, Duration = 70, InstructorIndex = 13, Students = 134, Color = "fccb90" }
            };

            for (int i = 0; i < courseData.Length; i++)
            {
                var course = courseData[i];
                var id = Guid.NewGuid();
                courseIds.Add(id);
                Courses.Add(new Course
                {
                    Id = id,
                    Title = course.Title,
                    Description = course.Description,
                    Category = course.Category,
                    Level = course.Level,
                    Price = course.Price,
                    DurationHours = course.Duration,
                    InstructorId = instructorIds[course.InstructorIndex],
                    Thumbnail = $"https://via.placeholder.com/400x250/{course.Color}/ffffff?text={Uri.EscapeDataString(course.Title)}",
                    IsPublished = true,
                    TotalStudents = course.Students,
                    CreatedAt = DateTime.UtcNow.AddMonths(-new Random().Next(1, 18))
                });
            }

            // ===== CREATE 15 LESSONS (For first course) =====
            var lessonTitles = new[]
            {
                "Introduction to C# and .NET", "Variables and Data Types", "Control Flow and Loops",
                "Methods and Functions", "Object-Oriented Programming Basics", "Classes and Objects",
                "Inheritance and Polymorphism", "Interfaces and Abstract Classes", "Exception Handling",
                "Collections and Generics", "LINQ Fundamentals", "File I/O Operations",
                "Asynchronous Programming", "Working with Databases", "Final Project"
            };

            for (int i = 0; i < 15; i++)
            {
                Lessons.Add(new Lesson
                {
                    Id = Guid.NewGuid(),
                    CourseId = courseIds[0], // First course
                    Title = lessonTitles[i],
                    Content = $"In this lesson, you'll learn about {lessonTitles[i]}. This comprehensive module covers all essential concepts with practical examples and hands-on exercises.",
                    OrderIndex = i + 1,
                    DurationMinutes = 25 + (i * 5),
                    CreatedAt = DateTime.UtcNow.AddDays(-60 + i)
                });
            }

            // ===== CREATE 15 ENROLLMENTS =====
            var random = new Random();
            for (int i = 0; i < 15; i++)
            {
                Enrollments.Add(new Enrollment
                {
                    Id = Guid.NewGuid(),
                    UserId = studentIds[i],
                    CourseId = courseIds[random.Next(0, courseIds.Count)],
                    Progress = random.Next(0, 101),
                    EnrolledAt = DateTime.UtcNow.AddDays(-random.Next(1, 90)),
                    CompletedAt = random.Next(0, 10) > 7 ? DateTime.UtcNow.AddDays(-random.Next(1, 30)) : null
                });
            }

            // ===== CREATE 15 REVIEWS =====
            var reviewComments = new[]
            {
                "Excellent course! The instructor explains everything clearly and the examples are practical.",
                "Very comprehensive content. I learned a lot and can apply it to my projects immediately.",
                "Great structure and pacing. The hands-on projects really helped solidify my understanding.",
                "Outstanding quality! Worth every penny. Highly recommend to anyone wanting to learn.",
                "The instructor is knowledgeable and engaging. Complex topics made simple.",
                "Perfect for beginners. Started with no knowledge and now I feel confident.",
                "Good course overall, but could use more advanced topics in the later sections.",
                "Amazing content! The real-world examples and projects are incredibly valuable.",
                "Best course I've taken on this platform. Clear explanations and great support.",
                "Thoroughly enjoyed this course. The instructor's teaching style is excellent.",
                "Very detailed and well-organized. Covers everything you need to know.",
                "Fantastic learning experience! The course exceeded my expectations.",
                "Solid course with practical skills. Would definitely recommend to others.",
                "Great introduction to the subject. Looking forward to more advanced courses.",
                "Absolutely loved it! The projects helped me build a strong portfolio."
            };

            for (int i = 0; i < 15; i++)
            {
                Reviews.Add(new Review
                {
                    Id = Guid.NewGuid(),
                    UserId = studentIds[i],
                    CourseId = courseIds[random.Next(0, Math.Min(5, courseIds.Count))], // Review first 5 courses
                    Rating = random.Next(4, 6), // 4 or 5 stars
                    Comment = reviewComments[i],
                    CreatedAt = DateTime.UtcNow.AddDays(-random.Next(1, 60))
                });
            }
        }
    }
}