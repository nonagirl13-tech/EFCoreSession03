using System;
using System.Collections.Generic;
using System.Linq;
using EFCoreSession03.DbContexts;
using EFCoreSession03.Models;
using EFCoreSession03.Enums;
using Microsoft.EntityFrameworkCore;

namespace EFCoreSession03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using AppDbContext context = new AppDbContext();

            // Part 02: Seed Students and Enrollments
            SeedStudentsAndEnrollments(context);

            // Part 03: Create
            AddInstructor(context);
            AddCourse(context);
            AddThreeStudents(context);
            EnrollStudent(context);

            // Part 03: Read
            FindCourseById(context, 1);
            FindCourseByTitle(context, "EF Core Advanced");
            FilterCoursesByPrice(context);
            GetSubCategories(context, 1);
            GetTopLevelCategories(context);
            DisplayCourseRoster(context, 1);

            // Part 03: Update
            ChangeCoursePrice(context, 1);
            UpdateEnrollmentProgress(context, 1, 1, 75);
            PublishCourse(context, 5);

            // Part 03: Delete
            UnenrollStudent(context, 5, 4);
            TryDeleteParentCategory(context, 1);
            SafeDeleteCategory(context, 5);
            DeleteCourseWithEnrollments(context, 4);

            // Part 03: Bulk Operations
            IncreasePublishedCoursesPrice(context, CourseLevel.Beginner);
            DeleteDroppedEnrollments(context);

            Console.WriteLine("\nAll operations completed.");
        }

        // ==========================================
        // PART 02: SEED STUDENTS AND ENROLLMENTS
        // ==========================================

        static void SeedStudentsAndEnrollments(AppDbContext context)
        {
            if (!context.Students.Any())
            {
                var students = new List<Student>
                {
                    new Student
                    {
                        FullName = "Ali Ahmed",
                        Email = "ali@example.com",
                        DateOfBirth = new DateTime(2000, 5, 10)
                    },
                    new Student
                    {
                        FullName = "Sara Mohamed",
                        Email = "sara@example.com",
                        DateOfBirth = new DateTime(2001, 3, 15)
                    },
                    new Student
                    {
                        FullName = "Omar Khaled",
                        Email = "omar@example.com",
                        DateOfBirth = new DateTime(1999, 8, 20)
                    },
                    new Student
                    {
                        FullName = "Mona Hassan",
                        Email = "mona.student@example.com",
                        DateOfBirth = new DateTime(2002, 1, 25)
                    },
                    new Student
                    {
                        FullName = "Youssef Ali",
                        Email = "youssef@example.com",
                        DateOfBirth = new DateTime(2000, 11, 5)
                    }
                };

                context.Students.AddRange(students);
                context.SaveChanges();

                var enrollments = new List<Enrollment>
                {
                    new Enrollment
                    {
                        StudentId = students[0].Id,
                        CourseId = 1,
                        EnrollmentDate = new DateTime(2024, 5, 1),
                        ProgressPercentage = 40,
                        Status = EnrollmentStatus.Active
                    },
                    new Enrollment
                    {
                        StudentId = students[0].Id,
                        CourseId = 2,
                        EnrollmentDate = new DateTime(2024, 5, 2),
                        ProgressPercentage = 100,
                        Status = EnrollmentStatus.Completed,
                        FinalGrade = 95
                    },
                    new Enrollment
                    {
                        StudentId = students[1].Id,
                        CourseId = 3,
                        EnrollmentDate = new DateTime(2024, 5, 3),
                        ProgressPercentage = 60,
                        Status = EnrollmentStatus.Active
                    },
                    new Enrollment
                    {
                        StudentId = students[1].Id,
                        CourseId = 4,
                        EnrollmentDate = new DateTime(2024, 5, 4),
                        ProgressPercentage = 100,
                        Status = EnrollmentStatus.Completed,
                        FinalGrade = 90
                    },
                    new Enrollment
                    {
                        StudentId = students[2].Id,
                        CourseId = 1,
                        EnrollmentDate = new DateTime(2024, 5, 5),
                        ProgressPercentage = 20,
                        Status = EnrollmentStatus.Active
                    },
                    new Enrollment
                    {
                        StudentId = students[2].Id,
                        CourseId = 2,
                        EnrollmentDate = new DateTime(2024, 5, 6),
                        ProgressPercentage = 30,
                        Status = EnrollmentStatus.Dropped
                    },
                    new Enrollment
                    {
                        StudentId = students[3].Id,
                        CourseId = 3,
                        EnrollmentDate = new DateTime(2024, 5, 7),
                        ProgressPercentage = 100,
                        Status = EnrollmentStatus.Completed,
                        FinalGrade = 88
                    },
                    new Enrollment
                    {
                        StudentId = students[4].Id,
                        CourseId = 4,
                        EnrollmentDate = new DateTime(2024, 5, 8),
                        ProgressPercentage = 10,
                        Status = EnrollmentStatus.Dropped
                    }
                };

                context.Enrollments.AddRange(enrollments);
                context.SaveChanges();

                Console.WriteLine("Students and Enrollments seeded successfully.");
            }
            else
            {
                Console.WriteLine("Students already exist. Seeding skipped.");
            }
        }

        // ==========================================
        // PART 03: CREATE
        // ==========================================

        static void AddInstructor(AppDbContext context)
        {
            string email = "nadia@example.com";

            var instructor = context.Instructors
                .FirstOrDefault(i => i.Email == email);

            if (instructor == null)
            {
                instructor = new Instructor
                {
                    FullName = "Nadia Ahmed",
                    Email = email,
                    Bio = "Experienced .NET Instructor",
                    JoinedDate = DateTime.Now
                };

                context.Instructors.Add(instructor);
                context.SaveChanges();

                Console.WriteLine($"Instructor added. Generated ID: {instructor.Id}");
            }
            else
            {
                Console.WriteLine("Instructor already exists.");
            }
        }

        static void AddCourse(AppDbContext context)
        {
            var instructor = context.Instructors
                .FirstOrDefault(i => i.Email == "nadia@example.com");

            var category = context.Categories.Find(1);

            if (instructor == null || category == null)
            {
                Console.WriteLine("Instructor or Category not found.");
                return;
            }

            string title = "EF Core Advanced";

            if (context.Courses.Any(c => c.Title == title))
            {
                Console.WriteLine("Course already exists.");
                return;
            }

            var course = new Course
            {
                Title = title,
                Description = "Advanced Entity Framework Core Course",
                Price = 1500,
                Level = CourseLevel.Advanced,
                IsPublished = true,
                PublishedDate = DateTime.Now,
                InstructorId = instructor.Id,
                CategoryId = category.Id
            };

            context.Courses.Add(course);
            context.SaveChanges();

            Console.WriteLine($"Course added successfully. ID: {course.Id}");
        }

        static void AddThreeStudents(AppDbContext context)
        {
            var students = new List<Student>();

            if (!context.Students.Any(s => s.Email == "mariam@example.com"))
            {
                students.Add(new Student
                {
                    FullName = "Mariam Ali",
                    Email = "mariam@example.com",
                    DateOfBirth = new DateTime(2001, 4, 10)
                });
            }

            if (!context.Students.Any(s => s.Email == "hassan@example.com"))
            {
                students.Add(new Student
                {
                    FullName = "Hassan Mohamed",
                    Email = "hassan@example.com",
                    DateOfBirth = new DateTime(2000, 6, 15)
                });
            }

            if (!context.Students.Any(s => s.Email == "laila@example.com"))
            {
                students.Add(new Student
                {
                    FullName = "Laila Ahmed",
                    Email = "laila@example.com",
                    DateOfBirth = new DateTime(2002, 2, 20)
                });
            }

            if (students.Count > 0)
            {
                context.Students.AddRange(students);
                context.SaveChanges();

                Console.WriteLine("Students added successfully.");

                foreach (var student in students)
                {
                    Console.WriteLine($"Student ID: {student.Id} - {student.FullName}");
                }
            }
            else
            {
                Console.WriteLine("The three students already exist.");
            }
        }

        static void EnrollStudent(AppDbContext context)
        {
            var student = context.Students
                .FirstOrDefault(s => s.Email == "mariam@example.com");

            var course = context.Courses.Find(1);

            if (student == null || course == null)
            {
                Console.WriteLine("Student or Course not found.");
                return;
            }

            if (!course.IsPublished)
            {
                Console.WriteLine("Cannot enroll in an unpublished course.");
                return;
            }

            bool alreadyEnrolled = context.Enrollments.Any(e =>
                e.StudentId == student.Id &&
                e.CourseId == course.Id);

            if (alreadyEnrolled)
            {
                Console.WriteLine("Student is already enrolled.");
                return;
            }

            var enrollment = new Enrollment
            {
                StudentId = student.Id,
                CourseId = course.Id,
                EnrollmentDate = DateTime.Now,
                ProgressPercentage = 0,
                Status = EnrollmentStatus.Active
            };

            context.Enrollments.Add(enrollment);
            context.SaveChanges();

            Console.WriteLine("Student enrolled successfully.");
        }

        // ==========================================
        // PART 03: READ
        // ==========================================

        static void FindCourseById(AppDbContext context, int id)
        {
            var course = context.Courses.Find(id);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }

            Console.WriteLine($"Course by ID: {course.Title}");
        }

        static void FindCourseByTitle(AppDbContext context, string title)
        {
            var course = context.Courses
                .FirstOrDefault(c => c.Title == title);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }

            Console.WriteLine($"Course by Title: {course.Title}");
        }

        static void FilterCoursesByPrice(AppDbContext context)
        {
            var courses = context.Courses
                .Where(c => c.Price >= 100 && c.Price <= 5000)
                .OrderByDescending(c => c.Price)
                .ToList();

            Console.WriteLine("\nCourses filtered by price:");

            foreach (var course in courses)
            {
                Console.WriteLine(
                    $"{course.Title} - {course.Level} - {course.Price}");
            }
        }

        static void GetSubCategories(AppDbContext context, int parentId)
        {
            var categories = context.Categories
                .Where(c => c.ParentCategoryId == parentId)
                .ToList();

            Console.WriteLine("\nSub Categories:");

            foreach (var category in categories)
            {
                Console.WriteLine(category.Name);
            }
        }

        static void GetTopLevelCategories(AppDbContext context)
        {
            var categories = context.Categories
                .Where(c => c.ParentCategoryId == null)
                .ToList();

            Console.WriteLine("\nTop Level Categories:");

            foreach (var category in categories)
            {
                Console.WriteLine(category.Name);
            }
        }

        static void DisplayCourseRoster(AppDbContext context, int courseId)
        {
            var studentIds = context.Enrollments
                .Where(e => e.CourseId == courseId)
                .Select(e => e.StudentId)
                .ToList();

            var students = context.Students
                .Where(s => studentIds.Contains(s.Id))
                .ToList();

            Console.WriteLine("\nCourse Roster:");
            Console.WriteLine($"Number of enrolled students: {students.Count}");

            foreach (var student in students)
            {
                Console.WriteLine(student.FullName);
            }
        }

        // ==========================================
        // PART 03: UPDATE
        // ==========================================

        static void ChangeCoursePrice(AppDbContext context, int courseId)
        {
            var course = context.Courses.Find(courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }

            course.Price += 100;
            context.SaveChanges();

            Console.WriteLine($"Course price updated: {course.Price}");
        }

        static void UpdateEnrollmentProgress(
            AppDbContext context,
            int studentId,
            int courseId,
            decimal progress)
        {
            if (progress < 0 || progress > 100)
            {
                Console.WriteLine("Progress must be between 0 and 100.");
                return;
            }

            var enrollment = context.Enrollments.Find(studentId, courseId);

            if (enrollment == null)
            {
                Console.WriteLine("Enrollment not found.");
                return;
            }

            enrollment.ProgressPercentage = progress;

            if (progress == 100)
            {
                enrollment.Status = EnrollmentStatus.Completed;
            }

            context.SaveChanges();

            Console.WriteLine("Enrollment progress updated.");
        }

        static void PublishCourse(AppDbContext context, int courseId)
        {
            var course = context.Courses.Find(courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }

            course.IsPublished = true;
            course.PublishedDate = DateTime.Now;

            context.SaveChanges();

            Console.WriteLine("Course published successfully.");
        }

        // ==========================================
        // PART 03: DELETE
        // ==========================================

        static void UnenrollStudent(
            AppDbContext context,
            int studentId,
            int courseId)
        {
            var enrollment = context.Enrollments.Find(studentId, courseId);

            if (enrollment == null)
            {
                Console.WriteLine("Enrollment not found.");
                return;
            }

            context.Enrollments.Remove(enrollment);
            context.SaveChanges();

            Console.WriteLine("Student unenrolled successfully.");
        }

        static void TryDeleteParentCategory(
            AppDbContext context,
            int categoryId)
        {
            var category = context.Categories.Find(categoryId);

            if (category == null)
            {
                Console.WriteLine("Category not found.");
                return;
            }

            bool hasCourses = context.Courses
                .Any(c => c.CategoryId == categoryId);

            bool hasSubCategories = context.Categories
                .Any(c => c.ParentCategoryId == categoryId);

            if (hasCourses || hasSubCategories)
            {
                Console.WriteLine(
                    "Cannot delete this category because it has related courses or subcategories.");
                return;
            }

            context.Categories.Remove(category);
            context.SaveChanges();

            Console.WriteLine("Category deleted successfully.");
        }

        static void SafeDeleteCategory(
            AppDbContext context,
            int categoryId)
        {
            var category = context.Categories.Find(categoryId);

            if (category == null)
            {
                Console.WriteLine("Category not found.");
                return;
            }

            bool hasSubCategories = context.Categories
                .Any(c => c.ParentCategoryId == categoryId);

            bool hasCourses = context.Courses
                .Any(c => c.CategoryId == categoryId);

            if (hasSubCategories || hasCourses)
            {
                Console.WriteLine(
                    "Cannot delete category because it has subcategories or courses.");
                return;
            }

            context.Categories.Remove(category);
            context.SaveChanges();

            Console.WriteLine("Category deleted safely.");
        }

        static void DeleteCourseWithEnrollments(
            AppDbContext context,
            int courseId)
        {
            var course = context.Courses.Find(courseId);

            if (course == null)
            {
                Console.WriteLine("Course not found.");
                return;
            }

            int countBefore = context.Enrollments
                .Count(e => e.CourseId == courseId);

            Console.WriteLine(
                $"Enrollments before deletion: {countBefore}");

            // Delete related enrollments first because the FK uses Restrict.
            context.Enrollments
                .Where(e => e.CourseId == courseId)
                .ExecuteDelete();

            context.Courses
                .Where(c => c.Id == courseId)
                .ExecuteDelete();

            int countAfter = context.Enrollments
                .Count(e => e.CourseId == courseId);

            Console.WriteLine(
                $"Enrollments after deletion: {countAfter}");

            Console.WriteLine("Course and its enrollments deleted.");
        }

        // ==========================================
        // PART 03: BULK OPERATIONS
        // ==========================================

        static void IncreasePublishedCoursesPrice(
            AppDbContext context,
            CourseLevel level)
        {
            int affectedRows = context.Courses
                .Where(c => c.IsPublished && c.Level == level)
                .ExecuteUpdate(setters =>
                    setters.SetProperty(
                        c => c.Price,
                        c => c.Price * 1.10m));

            Console.WriteLine(
                $"Published courses updated: {affectedRows}");
        }

        static void DeleteDroppedEnrollments(AppDbContext context)
        {
            int affectedRows = context.Enrollments
                .Where(e => e.Status == EnrollmentStatus.Dropped)
                .ExecuteDelete();

            Console.WriteLine(
                $"Dropped enrollments deleted: {affectedRows}");
        }
    }
}




