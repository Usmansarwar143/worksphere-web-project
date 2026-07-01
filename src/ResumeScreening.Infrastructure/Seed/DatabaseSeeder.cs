using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ResumeScreening.Domain.Entities;
using ResumeScreening.Domain.Enums;
using ResumeScreening.Infrastructure.Data;

namespace ResumeScreening.Infrastructure.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

        try
        {
            await context.Database.EnsureCreatedAsync();
            logger.LogInformation("Database created successfully");

            if (!await context.Skills.AnyAsync())
            {
                await SeedSkillsAsync(context);
                logger.LogInformation("Skills seeded successfully");
            }

            if (!await context.Users.AnyAsync())
            {
                await SeedUsersAsync(context);
                logger.LogInformation("Sample users seeded successfully");
            }

            if (!await context.Jobs.AnyAsync())
            {
                await SeedJobsAsync(context);
                logger.LogInformation("Sample jobs seeded successfully");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error seeding database");
        }
    }

    private static async Task SeedSkillsAsync(AppDbContext context)
    {
        var skills = new List<Skill>
        {
            // Programming Languages
            new() { Name = "C#", Category = "Programming Languages" },
            new() { Name = "JavaScript", Category = "Programming Languages" },
            new() { Name = "TypeScript", Category = "Programming Languages" },
            new() { Name = "Python", Category = "Programming Languages" },
            new() { Name = "Java", Category = "Programming Languages" },
            new() { Name = "Go", Category = "Programming Languages" },
            new() { Name = "Rust", Category = "Programming Languages" },
            new() { Name = "PHP", Category = "Programming Languages" },
            new() { Name = "Ruby", Category = "Programming Languages" },
            new() { Name = "Swift", Category = "Programming Languages" },
            new() { Name = "Kotlin", Category = "Programming Languages" },
            new() { Name = "SQL", Category = "Programming Languages" },
            new() { Name = "R", Category = "Programming Languages" },
            new() { Name = "Scala", Category = "Programming Languages" },
            new() { Name = "Dart", Category = "Programming Languages" },

            // Frontend Frameworks
            new() { Name = "React", Category = "Frontend" },
            new() { Name = "Angular", Category = "Frontend" },
            new() { Name = "Vue.js", Category = "Frontend" },
            new() { Name = "Next.js", Category = "Frontend" },
            new() { Name = "Svelte", Category = "Frontend" },
            new() { Name = "HTML", Category = "Frontend" },
            new() { Name = "CSS", Category = "Frontend" },
            new() { Name = "Tailwind CSS", Category = "Frontend" },
            new() { Name = "Bootstrap", Category = "Frontend" },
            new() { Name = "SASS", Category = "Frontend" },
            new() { Name = "jQuery", Category = "Frontend" },
            new() { Name = "Redux", Category = "Frontend" },
            new() { Name = "Webpack", Category = "Frontend" },
            new() { Name = "Vite", Category = "Frontend" },

            // Backend Frameworks
            new() { Name = "ASP.NET Core", Category = "Backend" },
            new() { Name = "Node.js", Category = "Backend" },
            new() { Name = "Express.js", Category = "Backend" },
            new() { Name = "Django", Category = "Backend" },
            new() { Name = "Flask", Category = "Backend" },
            new() { Name = "Spring Boot", Category = "Backend" },
            new() { Name = "FastAPI", Category = "Backend" },
            new() { Name = "Ruby on Rails", Category = "Backend" },
            new() { Name = "NestJS", Category = "Backend" },
            new() { Name = "Laravel", Category = "Backend" },
            new() { Name = "GraphQL", Category = "Backend" },
            new() { Name = "REST API", Category = "Backend" },
            new() { Name = "gRPC", Category = "Backend" },
            new() { Name = "SignalR", Category = "Backend" },

            // Databases
            new() { Name = "SQL Server", Category = "Database" },
            new() { Name = "PostgreSQL", Category = "Database" },
            new() { Name = "MySQL", Category = "Database" },
            new() { Name = "MongoDB", Category = "Database" },
            new() { Name = "Redis", Category = "Database" },
            new() { Name = "Elasticsearch", Category = "Database" },
            new() { Name = "SQLite", Category = "Database" },
            new() { Name = "CosmosDB", Category = "Database" },
            new() { Name = "DynamoDB", Category = "Database" },
            new() { Name = "Firebase", Category = "Database" },
            new() { Name = "Oracle", Category = "Database" },
            new() { Name = "Cassandra", Category = "Database" },

            // Cloud & DevOps
            new() { Name = "Azure", Category = "Cloud & DevOps" },
            new() { Name = "AWS", Category = "Cloud & DevOps" },
            new() { Name = "Google Cloud", Category = "Cloud & DevOps" },
            new() { Name = "Docker", Category = "Cloud & DevOps" },
            new() { Name = "Kubernetes", Category = "Cloud & DevOps" },
            new() { Name = "CI/CD", Category = "Cloud & DevOps" },
            new() { Name = "Jenkins", Category = "Cloud & DevOps" },
            new() { Name = "GitHub Actions", Category = "Cloud & DevOps" },
            new() { Name = "Terraform", Category = "Cloud & DevOps" },
            new() { Name = "Ansible", Category = "Cloud & DevOps" },
            new() { Name = "Linux", Category = "Cloud & DevOps" },
            new() { Name = "Nginx", Category = "Cloud & DevOps" },
            new() { Name = "Azure DevOps", Category = "Cloud & DevOps" },

            // Data & AI
            new() { Name = "Machine Learning", Category = "Data & AI" },
            new() { Name = "Deep Learning", Category = "Data & AI" },
            new() { Name = "TensorFlow", Category = "Data & AI" },
            new() { Name = "PyTorch", Category = "Data & AI" },
            new() { Name = "Natural Language Processing", Category = "Data & AI" },
            new() { Name = "Computer Vision", Category = "Data & AI" },
            new() { Name = "Data Analysis", Category = "Data & AI" },
            new() { Name = "Pandas", Category = "Data & AI" },
            new() { Name = "NumPy", Category = "Data & AI" },
            new() { Name = "Power BI", Category = "Data & AI" },
            new() { Name = "Tableau", Category = "Data & AI" },
            new() { Name = "Apache Spark", Category = "Data & AI" },

            // Tools & Practices
            new() { Name = "Git", Category = "Tools & Practices" },
            new() { Name = "Agile", Category = "Tools & Practices" },
            new() { Name = "Scrum", Category = "Tools & Practices" },
            new() { Name = "JIRA", Category = "Tools & Practices" },
            new() { Name = "Unit Testing", Category = "Tools & Practices" },
            new() { Name = "Integration Testing", Category = "Tools & Practices" },
            new() { Name = "TDD", Category = "Tools & Practices" },
            new() { Name = "Design Patterns", Category = "Tools & Practices" },
            new() { Name = "Microservices", Category = "Tools & Practices" },
            new() { Name = "Clean Architecture", Category = "Tools & Practices" },
            new() { Name = "SOLID Principles", Category = "Tools & Practices" },
            new() { Name = "RESTful Services", Category = "Tools & Practices" },
            new() { Name = "Entity Framework", Category = "Tools & Practices" },
            new() { Name = "LINQ", Category = "Tools & Practices" },

            // Mobile
            new() { Name = "React Native", Category = "Mobile" },
            new() { Name = "Flutter", Category = "Mobile" },
            new() { Name = "iOS Development", Category = "Mobile" },
            new() { Name = "Android Development", Category = "Mobile" },
            new() { Name = "Xamarin", Category = "Mobile" },
            new() { Name = "MAUI", Category = "Mobile" },

            // Security
            new() { Name = "OAuth", Category = "Security" },
            new() { Name = "JWT", Category = "Security" },
            new() { Name = "OWASP", Category = "Security" },
            new() { Name = "Encryption", Category = "Security" },
            new() { Name = "Cybersecurity", Category = "Security" },
            new() { Name = "Penetration Testing", Category = "Security" },

            // Soft Skills
            new() { Name = "Team Leadership", Category = "Soft Skills" },
            new() { Name = "Communication", Category = "Soft Skills" },
            new() { Name = "Problem Solving", Category = "Soft Skills" },
            new() { Name = "Project Management", Category = "Soft Skills" },
            new() { Name = "Mentoring", Category = "Soft Skills" },
            new() { Name = "Technical Writing", Category = "Soft Skills" },

            // Architecture
            new() { Name = "System Design", Category = "Architecture" },
            new() { Name = "Event-Driven Architecture", Category = "Architecture" },
            new() { Name = "CQRS", Category = "Architecture" },
            new() { Name = "Domain-Driven Design", Category = "Architecture" },
            new() { Name = "Message Queues", Category = "Architecture" },
            new() { Name = "RabbitMQ", Category = "Architecture" },
            new() { Name = "Apache Kafka", Category = "Architecture" },
            new() { Name = "Service Bus", Category = "Architecture" },
        };

        await context.Skills.AddRangeAsync(skills);
        await context.SaveChangesAsync();
    }

    private static async Task SeedUsersAsync(AppDbContext context)
    {
        var users = new List<User>
        {
            new()
            {
                FullName = "Sarah Mitchell",
                Email = "recruiter@demo.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
                Role = UserRole.Recruiter,
                ExperienceLevel = ExperienceLevel.Senior
            },
            new()
            {
                FullName = "John Developer",
                Email = "candidate@demo.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
                Role = UserRole.Candidate,
                ExperienceLevel = ExperienceLevel.Mid
            }
        };

        await context.Users.AddRangeAsync(users);
        await context.SaveChangesAsync();
    }

    private static async Task SeedJobsAsync(AppDbContext context)
    {
        var recruiter = await context.Users.FirstAsync(u => u.Role == UserRole.Recruiter);
        var skills = await context.Skills.ToListAsync();

        var getSkillId = (string name) => skills.First(s => s.Name == name).Id;

        var jobs = new List<Job>
        {
            new()
            {
                RecruiterId = recruiter.Id,
                Title = "Senior Full-Stack .NET Developer",
                Description = "We are looking for an experienced Full-Stack Developer proficient in ASP.NET Core and React. You will design and build scalable web applications, implement RESTful APIs, and collaborate with cross-functional teams. Experience with cloud platforms and CI/CD pipelines is a plus.",
                ExperienceLevel = ExperienceLevel.Senior,
                Location = "New York, NY (Hybrid)",
                JobSkills = new List<JobSkill>
                {
                    new() { SkillId = getSkillId("C#"), Weight = 5, IsRequired = true },
                    new() { SkillId = getSkillId("ASP.NET Core"), Weight = 5, IsRequired = true },
                    new() { SkillId = getSkillId("React"), Weight = 4, IsRequired = true },
                    new() { SkillId = getSkillId("SQL Server"), Weight = 4, IsRequired = true },
                    new() { SkillId = getSkillId("Entity Framework"), Weight = 3, IsRequired = true },
                    new() { SkillId = getSkillId("Docker"), Weight = 2, IsRequired = false },
                    new() { SkillId = getSkillId("Azure"), Weight = 2, IsRequired = false },
                    new() { SkillId = getSkillId("Unit Testing"), Weight = 3, IsRequired = true },
                }
            },
            new()
            {
                RecruiterId = recruiter.Id,
                Title = "Frontend React Developer",
                Description = "Join our team as a Frontend Developer specializing in React and modern JavaScript. You will build responsive, performant user interfaces, implement state management solutions, and ensure cross-browser compatibility.",
                ExperienceLevel = ExperienceLevel.Mid,
                Location = "San Francisco, CA (Remote)",
                JobSkills = new List<JobSkill>
                {
                    new() { SkillId = getSkillId("React"), Weight = 5, IsRequired = true },
                    new() { SkillId = getSkillId("TypeScript"), Weight = 5, IsRequired = true },
                    new() { SkillId = getSkillId("CSS"), Weight = 4, IsRequired = true },
                    new() { SkillId = getSkillId("Redux"), Weight = 3, IsRequired = true },
                    new() { SkillId = getSkillId("Next.js"), Weight = 3, IsRequired = false },
                    new() { SkillId = getSkillId("HTML"), Weight = 3, IsRequired = true },
                    new() { SkillId = getSkillId("Git"), Weight = 2, IsRequired = true },
                }
            },
            new()
            {
                RecruiterId = recruiter.Id,
                Title = "Python Data Engineer",
                Description = "We are seeking a Data Engineer with strong Python skills to build and maintain data pipelines. You will work with large datasets, implement ETL processes, and collaborate with data scientists.",
                ExperienceLevel = ExperienceLevel.Mid,
                Location = "Austin, TX (On-site)",
                JobSkills = new List<JobSkill>
                {
                    new() { SkillId = getSkillId("Python"), Weight = 5, IsRequired = true },
                    new() { SkillId = getSkillId("SQL"), Weight = 5, IsRequired = true },
                    new() { SkillId = getSkillId("Apache Spark"), Weight = 4, IsRequired = true },
                    new() { SkillId = getSkillId("AWS"), Weight = 3, IsRequired = true },
                    new() { SkillId = getSkillId("Docker"), Weight = 2, IsRequired = false },
                    new() { SkillId = getSkillId("Pandas"), Weight = 3, IsRequired = true },
                    new() { SkillId = getSkillId("PostgreSQL"), Weight = 3, IsRequired = false },
                }
            },
            new()
            {
                RecruiterId = recruiter.Id,
                Title = "DevOps Engineer",
                Description = "Looking for a DevOps Engineer to manage our cloud infrastructure, implement CI/CD pipelines, and ensure system reliability. Strong knowledge of containerization and Infrastructure as Code is required.",
                ExperienceLevel = ExperienceLevel.Senior,
                Location = "Seattle, WA (Remote)",
                JobSkills = new List<JobSkill>
                {
                    new() { SkillId = getSkillId("Docker"), Weight = 5, IsRequired = true },
                    new() { SkillId = getSkillId("Kubernetes"), Weight = 5, IsRequired = true },
                    new() { SkillId = getSkillId("AWS"), Weight = 4, IsRequired = true },
                    new() { SkillId = getSkillId("CI/CD"), Weight = 4, IsRequired = true },
                    new() { SkillId = getSkillId("Terraform"), Weight = 4, IsRequired = true },
                    new() { SkillId = getSkillId("Linux"), Weight = 3, IsRequired = true },
                    new() { SkillId = getSkillId("Python"), Weight = 2, IsRequired = false },
                    new() { SkillId = getSkillId("GitHub Actions"), Weight = 2, IsRequired = false },
                }
            }
        };

        await context.Jobs.AddRangeAsync(jobs);
        await context.SaveChangesAsync();
    }
}
