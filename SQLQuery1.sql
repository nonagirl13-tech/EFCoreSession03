USE EFCoreSession03;
GO

INSERT INTO dbo.Students (FullName, Email, DateOfBirth)
VALUES
('Ali Ahmed', 'ali@example.com', '2000-05-10'),
('Sara Mohamed', 'sara@example.com', '2001-03-15'),
('Omar Khaled', 'omar@example.com', '1999-08-20'),
('Mona Hassan', 'mona.student@example.com', '2002-01-25'),
('Youssef Ali', 'youssef@example.com', '2000-11-05');

INSERT INTO dbo.Enrollments
(StudentId, CourseId, EnrollmentDate, ProgressPercentage, Status, FinalGrade)
VALUES
(1, 1, '2024-05-01', 40, 0, NULL),
(1, 2, '2024-05-02', 100, 1, 95),
(2, 3, '2024-05-03', 60, 0, NULL),
(2, 4, '2024-05-04', 100, 1, 90),
(3, 1, '2024-05-05', 20, 0, NULL),
(3, 2, '2024-05-06', 30, 2, NULL),
(4, 3, '2024-05-07', 100, 1, 88),
(5, 4, '2024-05-08', 10, 2, NULL);

SELECT COUNT(*) AS StudentsCount FROM dbo.Students;
SELECT COUNT(*) AS EnrollmentsCount FROM dbo.Enrollments;