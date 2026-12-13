CREATE DATABASE QuizManagementDB;
GO
USE QuizManagementDB;
GO

-- TABLES
CREATE TABLE Users (
    UserID       INT IDENTITY(1,1) PRIMARY KEY,
    FullName     NVARCHAR(100) NOT NULL,
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash VARBINARY(32) NOT NULL,
    Role         VARCHAR(10)   NOT NULL CHECK (Role IN ('Admin','Student'))
);
CREATE TABLE Subjects (
    SubjectID   INT IDENTITY(1,1) PRIMARY KEY,
    SubjectName NVARCHAR(100) NOT NULL UNIQUE
);
CREATE TABLE Quizzes (
    QuizID          INT IDENTITY(1,1) PRIMARY KEY,
    SubjectID       INT NOT NULL REFERENCES Subjects(SubjectID),
    Title           NVARCHAR(150) NOT NULL,
    DurationMinutes INT NOT NULL CHECK (DurationMinutes > 0)
);
CREATE TABLE Questions (
    QuestionID    INT IDENTITY(1,1) PRIMARY KEY,
    QuizID        INT NOT NULL REFERENCES Quizzes(QuizID) ON DELETE CASCADE,
    QuestionText  NVARCHAR(500) NOT NULL,
    OptionA       NVARCHAR(200) NOT NULL,
    OptionB       NVARCHAR(200) NOT NULL,
    OptionC       NVARCHAR(200) NOT NULL,
    OptionD       NVARCHAR(200) NOT NULL,
    CorrectOption CHAR(1) NOT NULL CHECK (CorrectOption IN ('A','B','C','D'))
);
CREATE TABLE Results (
    ResultID       INT IDENTITY(1,1) PRIMARY KEY,
    UserID         INT NOT NULL REFERENCES Users(UserID),
    QuizID         INT NOT NULL REFERENCES Quizzes(QuizID),
    Score          INT NOT NULL CHECK (Score >= 0),
    TotalQuestions INT NOT NULL CHECK (TotalQuestions > 0),
    AttemptDate    DATETIME NOT NULL DEFAULT GETDATE(),
    CHECK (Score <= TotalQuestions)
);
CREATE TABLE ResultLog (
    LogID    INT IDENTITY(1,1) PRIMARY KEY,
    ResultID INT NOT NULL,
    LoggedAt DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- SAMPLE DATA
INSERT INTO Users (FullName, Username, PasswordHash, Role) VALUES
(N'System Admin', N'admin', HASHBYTES('SHA2_256', N'admin123'), 'Admin'),
(N'Ali Khan', N'ali', HASHBYTES('SHA2_256', N'ali123'), 'Student');
INSERT INTO Subjects (SubjectName) VALUES (N'Database Systems');
INSERT INTO Quizzes (SubjectID, Title, DurationMinutes) VALUES (1, N'SQL Basics', 10);
INSERT INTO Questions (QuizID, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectOption) VALUES
(1, N'Which command reads data?', N'INSERT', N'SELECT', N'DELETE', N'DROP', 'B'),
(1, N'Which key uniquely identifies a row?', N'Primary key', N'Foreign key', N'Null key', N'Index page', 'A');
GO

-- LOGIN
CREATE OR ALTER PROCEDURE sp_Login @Username NVARCHAR(50), @Password NVARCHAR(50) AS
    SELECT UserID, FullName, Role FROM Users
    WHERE Username = @Username AND PasswordHash = HASHBYTES('SHA2_256', @Password);
GO
-- SUBJECTS
CREATE OR ALTER PROCEDURE sp_AddSubject @SubjectName NVARCHAR(100) AS
    INSERT INTO Subjects (SubjectName) VALUES (@SubjectName);
GO
CREATE OR ALTER PROCEDURE sp_UpdateSubject @SubjectID INT, @SubjectName NVARCHAR(100) AS
    UPDATE Subjects SET SubjectName = @SubjectName WHERE SubjectID = @SubjectID;
GO
CREATE OR ALTER PROCEDURE sp_DeleteSubject @SubjectID INT AS
    DELETE FROM Subjects WHERE SubjectID = @SubjectID;
GO
CREATE OR ALTER PROCEDURE sp_SearchSubjects @Search NVARCHAR(100) = N'' AS
    SELECT SubjectID, SubjectName FROM Subjects
    WHERE SubjectName LIKE N'%' + @Search + N'%' ORDER BY SubjectID;
GO
-- QUIZZES
CREATE OR ALTER PROCEDURE sp_AddQuiz @SubjectID INT, @Title NVARCHAR(150), @DurationMinutes INT AS
    INSERT INTO Quizzes (SubjectID, Title, DurationMinutes) VALUES (@SubjectID, @Title, @DurationMinutes);
GO
CREATE OR ALTER PROCEDURE sp_UpdateQuiz @QuizID INT, @SubjectID INT, @Title NVARCHAR(150), @DurationMinutes INT AS
    UPDATE Quizzes SET SubjectID = @SubjectID, Title = @Title, DurationMinutes = @DurationMinutes
    WHERE QuizID = @QuizID;
GO
CREATE OR ALTER PROCEDURE sp_DeleteQuiz @QuizID INT AS
    DELETE FROM Quizzes WHERE QuizID = @QuizID;
GO
CREATE OR ALTER PROCEDURE sp_SearchQuizzes @Search NVARCHAR(150) = N'' AS
    SELECT q.QuizID, q.SubjectID, s.SubjectName, q.Title, q.DurationMinutes
    FROM Quizzes q JOIN Subjects s ON s.SubjectID = q.SubjectID
    WHERE q.Title LIKE N'%' + @Search + N'%';
GO
-- QUESTIONS
CREATE OR ALTER PROCEDURE sp_AddQuestion @QuizID INT, @QuestionText NVARCHAR(500),
    @OptionA NVARCHAR(200), @OptionB NVARCHAR(200), @OptionC NVARCHAR(200), @OptionD NVARCHAR(200),
    @CorrectOption CHAR(1) AS
    INSERT INTO Questions (QuizID, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectOption)
    VALUES (@QuizID, @QuestionText, @OptionA, @OptionB, @OptionC, @OptionD, @CorrectOption);
GO
CREATE OR ALTER PROCEDURE sp_UpdateQuestion @QuestionID INT, @QuizID INT, @QuestionText NVARCHAR(500),
    @OptionA NVARCHAR(200), @OptionB NVARCHAR(200), @OptionC NVARCHAR(200), @OptionD NVARCHAR(200),
    @CorrectOption CHAR(1) AS
    UPDATE Questions SET QuizID = @QuizID, QuestionText = @QuestionText, OptionA = @OptionA,
        OptionB = @OptionB, OptionC = @OptionC, OptionD = @OptionD, CorrectOption = @CorrectOption
    WHERE QuestionID = @QuestionID;
GO
CREATE OR ALTER PROCEDURE sp_DeleteQuestion @QuestionID INT AS
    DELETE FROM Questions WHERE QuestionID = @QuestionID;
GO
CREATE OR ALTER PROCEDURE sp_SearchQuestions @QuizID INT, @Search NVARCHAR(500) = N'' AS
    SELECT * FROM Questions WHERE QuizID = @QuizID AND QuestionText LIKE N'%' + @Search + N'%';
GO
-- STUDENTS
CREATE OR ALTER PROCEDURE sp_AddStudent @FullName NVARCHAR(100), @Username NVARCHAR(50), @Password NVARCHAR(50) AS
    INSERT INTO Users (FullName, Username, PasswordHash, Role)
    VALUES (@FullName, @Username, HASHBYTES('SHA2_256', @Password), 'Student');
GO
CREATE OR ALTER PROCEDURE sp_UpdateStudent @UserID INT, @FullName NVARCHAR(100), @Username NVARCHAR(50) AS
    UPDATE Users SET FullName = @FullName, Username = @Username WHERE UserID = @UserID AND Role = 'Student';
GO
CREATE OR ALTER PROCEDURE sp_DeleteStudent @UserID INT AS
    DELETE FROM Users WHERE UserID = @UserID AND Role = 'Student';
GO
CREATE OR ALTER PROCEDURE sp_SearchStudents @Search NVARCHAR(100) = N'' AS
    SELECT UserID, FullName, Username FROM Users
    WHERE Role = 'Student' AND (FullName LIKE N'%' + @Search + N'%' OR Username LIKE N'%' + @Search + N'%');
GO
-- RESULTS
CREATE OR ALTER PROCEDURE sp_SaveResult @UserID INT, @QuizID INT, @Score INT, @TotalQuestions INT AS
    INSERT INTO Results (UserID, QuizID, Score, TotalQuestions)
    VALUES (@UserID, @QuizID, @Score, @TotalQuestions);
GO
CREATE OR ALTER FUNCTION fn_Percentage (@Score INT, @Total INT)
RETURNS DECIMAL(5,2) AS
BEGIN
    RETURN @Score * 100.0 / NULLIF(@Total, 0);
END;
GO
CREATE OR ALTER VIEW vw_Results AS
    SELECT r.ResultID, r.UserID, u.FullName, q.Title, r.Score, r.TotalQuestions,
           dbo.fn_Percentage(r.Score, r.TotalQuestions) AS Percentage, r.AttemptDate
    FROM Results r
    JOIN Users u ON u.UserID = r.UserID
    JOIN Quizzes q ON q.QuizID = r.QuizID;
GO
CREATE OR ALTER PROCEDURE sp_GetResults @UserID INT = NULL AS
    SELECT FullName, Title, Score, TotalQuestions, Percentage, AttemptDate
    FROM vw_Results
    WHERE @UserID IS NULL OR UserID = @UserID
    ORDER BY AttemptDate DESC;
GO
-- TRIGGER
CREATE OR ALTER TRIGGER trg_ResultLog ON Results AFTER INSERT AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO ResultLog (ResultID) SELECT ResultID FROM inserted;
END;
GO