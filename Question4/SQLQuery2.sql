create database StudentDb;

USE StudentDb;

CREATE TABLE Student (
    Rn INT PRIMARY KEY,
    Name NVARCHAR(100),
    Batch NVARCHAR(50),
    Marks INT
);

INSERT INTO Student (Rn, Name, Batch, Marks) VALUES
(1, 'Aakash', 'CS2025', 88),
(2, 'Ravi', 'CS2025', 75),
(3, 'Neha', 'IT2025', 92),
(4, 'Suresh', 'EC2025', 67),
(5, 'Priya', 'CS2024', 81);


SELECT * FROM Student;