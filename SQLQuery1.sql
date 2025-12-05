-- ******************************************************
-- 1. تنظيف الجداول الفرعية أولاً (حيث توجد المفاتيح الخارجية)
-- ******************************************************
DROP TABLE IF EXISTS Revision;
DROP TABLE IF EXISTS Memorization;
DROP TABLE IF EXISTS Attendance;
DROP TABLE IF EXISTS StudentClasses;
DROP TABLE IF EXISTS ClassTeachers;
DROP TABLE IF EXISTS Users;

-- ******************************************************
-- 2. تنظيف الجداول الرئيسية
-- ******************************************************
DROP TABLE IF EXISTS Students;
DROP TABLE IF EXISTS Teachers;
DROP TABLE IF EXISTS Classes;
GO

-- ******************************************************
-- 3. إعادة إنشاء الجداول بالترتيب الصحيح
-- ******************************************************

-- المجموعة الأولى: الجداول الرئيسية
CREATE TABLE Teachers (
    TeacherID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    JoinDate DATE,
    Notes NVARCHAR(MAX)
);
GO

CREATE TABLE Students (
    StudentID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    BirthDate DATE,
    Phone NVARCHAR(20),
    ParentName NVARCHAR(100),
    JoinDate DATE NOT NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Active' 
);
GO

CREATE TABLE Classes (
    ClassID INT IDENTITY(1,1) PRIMARY KEY,
    ClassName NVARCHAR(100) NOT NULL,
    LevelType NVARCHAR(50) NOT NULL, 
    ScheduleDays NVARCHAR(200)       
);
GO

CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(100),
    Role NVARCHAR(50) NOT NULL,
    RelatedEntityID INT NULL
);
GO

-- المجموعة الثانية: جداول العلاقات الوسيطة
CREATE TABLE ClassTeachers (
    ClassTeacherID INT IDENTITY(1,1) PRIMARY KEY,
    ClassID INT NOT NULL,
    TeacherID INT NOT NULL,
    CONSTRAINT FK_ClassTeachers_Class FOREIGN KEY (ClassID) REFERENCES Classes(ClassID),
    CONSTRAINT FK_ClassTeachers_Teacher FOREIGN KEY (TeacherID) REFERENCES Teachers(TeacherID),
    CONSTRAINT UQ_ClassTeachers UNIQUE (ClassID, TeacherID) 
);
GO

CREATE TABLE StudentClasses (
    StudentClassID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT NOT NULL,
    ClassID INT NOT NULL,
    CONSTRAINT FK_StudentClasses_Student FOREIGN KEY (StudentID) REFERENCES Students(StudentID),
    CONSTRAINT FK_StudentClasses_Class FOREIGN KEY (ClassID) REFERENCES Classes(ClassID),
    CONSTRAINT UQ_StudentClasses UNIQUE (StudentID, ClassID)
);
GO

-- المجموعة الثالثة: جداول العمليات اليومية
CREATE TABLE Attendance (
    AttID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT NOT NULL,
    ClassID INT NOT NULL,
    Date DATE NOT NULL,
    Status NVARCHAR(20) NOT NULL, 
    CONSTRAINT FK_Attendance_Student FOREIGN KEY (StudentID) REFERENCES Students(StudentID),
    CONSTRAINT FK_Attendance_Class FOREIGN KEY (ClassID) REFERENCES Classes(ClassID),
    CONSTRAINT UQ_Attendance UNIQUE (StudentID, ClassID, Date) 
);
GO

CREATE TABLE Memorization (
    MemID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT NOT NULL,
    ClassID INT NOT NULL,
    Date DATE NOT NULL,
    Surah NVARCHAR(100),
    FromAyah INT,
    -- تم تصحيح الخطأ هنا (حذف كلمة INT المكررة)
    ToAyah INT,               
    Evaluation INT,               
    Notes NVARCHAR(MAX),
    
    CONSTRAINT FK_Memorization_Student FOREIGN KEY (StudentID) REFERENCES Students(StudentID),
    CONSTRAINT FK_Memorization_Class FOREIGN KEY (ClassID) REFERENCES Classes(ClassID),
    
    CONSTRAINT UQ_Memorization UNIQUE (StudentID, ClassID, Date)
);
GO

CREATE TABLE Revision (
    RevID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT NOT NULL,
    ClassID INT NOT NULL,
    Date DATE NOT NULL,
    Surah NVARCHAR(100),
    Pages INT,
    Evaluation INT,
    CONSTRAINT FK_Revision_Student FOREIGN KEY (StudentID) REFERENCES Students(StudentID),
    CONSTRAINT FK_Revision_Class FOREIGN KEY (ClassID) REFERENCES Classes(ClassID),
    CONSTRAINT UQ_Revision UNIQUE (StudentID, ClassID, Date)
);
GO