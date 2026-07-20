# FAPANESE - Entity Diagram & Database Structure

## 📊 Entity Relationship Overview

```
┌─────────────────────────────────────────────────────────────────┐
│                        USER MANAGEMENT                          │
├─────────────────────────────────────────────────────────────────┤
│
│  ┌──────────────┐
│  │    User      │ (users table)
│  ├──────────────┤
│  │ • Id (PK)    │
│  │ • Email      │ (Unique)
│  │ • Password   │
│  │ • Status     │ (0-3)
│  │ • CreatedAt  │
│  └──────────────┘
│      │  │
│      │  └─────────────────┐
│      │                    │
│   1:1│                    │1:1
│      │                    │
│      ▼                    ▼
│  ┌──────────────┐    ┌──────────────┐
│  │  Lecturer    │    │   Student    │ (students table)
│  ├──────────────┤    ├──────────────┤
│  │ • Id (FK)    │    │ • Id (FK)    │
│  │ • FirstName  │    │ • FirstName  │
│  │ • LastName   │    │ • LastName   │
│  │ • Expertise  │    │ • StudentCode│
│  │ • AvtUrl     │    │ • Campus     │
│  │ • Bio        │    │ • AvtUrl     │
│  │ • DateOfBirth│    │ • DateOfBirth│
│  └──────────────┘    └──────────────┘
│
│  ┌──────────────┐
│  │  UserRole    │ (user_roles table - Many-to-Many)
│  ├──────────────┤
│  │ • UserId (FK)│
│  │ • RoleName(FK)
│  └──────────────┘
│         │
│         │ Many
│         │
│         ▼
│  ┌──────────────┐
│  │    Role      │ (roles table)
│  ├──────────────┤
│  │ • RoleName(PK)
│  │ • Description│
│  └──────────────┘
│      │
│      │ Many (via role_permissions)
│      │
│      ▼
│  ┌──────────────┐
│  │ Permission   │
│  ├──────────────┤
│  │ • Id (PK)    │
│  │ • Name       │
│  └──────────────┘
│
└─────────────────────────────────────────────────────────────────┘


┌─────────────────────────────────────────────────────────────────┐
│                    COURSES & LESSONS                            │
├─────────────────────────────────────────────────────────────────┤
│
│  ┌──────────────┐
│  │   Course     │ (course table)
│  ├──────────────┤
│  │ • Id (PK)    │
│  │ • CourseName │
│  │ • Description│
│  │ • Level (N5-N1)
│  │ • Code(Unique)
│  │ • Price      │
│  │ • Duration   │
│  └──────────────┘
│      │  │  │
│      │  │  └──────┐
│      │  │         │
│   1:N│  │1:N      │1:N
│      │  │         │
│      ▼  ▼         ▼
│  ┌──────────────┐ ┌──────────────┐ ┌──────────────┐
│  │   Lesson     │ │  Overview    │ │ StudentCourse│
│  ├──────────────┤ ├──────────────┤ ├──────────────┤
│  │ • Id (PK)    │ │ • Id (PK)    │ │ • StudentId  │
│  │ • CourseId   │ │ • CourseId   │ │ • CourseId   │
│  │ • Name       │ │ • Name       │ │ • EnrollDate │
│  │ • Order      │ │ • Order      │ └──────────────┘
│  └──────────────┘ └──────────────┘
│      │                  │
│      │                  │
│   1:N│              1:N │
│      │                  │
│      ▼                  ▼
│  ┌──────────────┐ ┌──────────────┐
│  │ LessonPart   │ │OverviewPart  │
│  ├──────────────┤ ├──────────────┤
│  │ • Id (PK)    │ │ • Id (PK)    │
│  │ • LessonId   │ │ • OverviewId │
│  │ • Type       │ │ • Type       │
│  └──────────────┘ └──────────────┘
│      │
│      │ 1:N
│      │
│      ▼
│  ┌──────────────┐
│  │LessonSubPart │
│  ├──────────────┤
│  │ • Id (PK)    │
│  │ • LessonPartId
│  │ • Type       │
│  └──────────────┘
│
└─────────────────────────────────────────────────────────────────┘


┌─────────────────────────────────────────────────────────────────┐
│                   CLASSES & ENROLLMENT                          │
├─────────────────────────────────────────────────────────────────┤
│
│  ┌──────────────┐
│  │ ClassCourse  │ (class_course table)
│  ├──────────────┤
│  │ • Id (PK)    │
│  │ • ClassName  │
│  │ • Semester   │
│  │ • CourseId(FK)
│  │ • LecturerId │
│  └──────────────┘
│       │  │
│       │  └─────────────────┐
│       │                    │
│   1:N │                    │ 1:N
│       │                    │
│       ▼                    ▼
│  ┌──────────────┐   ┌──────────────┐
│  │StudentClass  │   │ClassMaterial │ (Composite Key)
│  ├──────────────┤   ├──────────────┤
│  │ • StudentId  │   │ • ClassCourseId
│  │ • ClassCourseId
│  │ • EnrollDate │   │ • MaterialId │
│  └──────────────┘   └──────────────┘
│       │                   │
│       │                   │
│       │               1:N │
│       │                   │
│       │                   ▼
│       │            ┌──────────────┐
│       │            │  Material    │
│       │            ├──────────────┤
│       │            │ • Id (PK)    │
│       │            │ • Title      │
│       │            │ • Content    │
│       │            │ • LecturerId │
│       │            └──────────────┘
│       │
│       │
│    N:1│ (Each student enrolled in class)
│       │
│       └─── Student (via StudentClass)
│
└─────────────────────────────────────────────────────────────────┘


┌─────────────────────────────────────────────────────────────────┐
│                      EXAMS & SPEAKING                           │
├─────────────────────────────────────────────────────────────────┤
│
│  ┌──────────────┐
│  │ FinalExam    │
│  ├──────────────┤
│  │ • Id (PK)    │
│  │ • CourseId   │
│  │ • Type       │
│  └──────────────┘
│
│  ┌──────────────┐
│  │ MiddleExam   │
│  ├──────────────┤
│  │ • Id (PK)    │
│  │ • CourseId   │
│  └──────────────┘
│
│  ┌──────────────┐
│  │SpeakingExam  │
│  ├──────────────┤
│  │ • Id (PK)    │
│  │ • CourseId   │
│  │ • Type       │
│  └──────────────┘
│       │
│       │ 1:N
│       │
│       ▼
│  ┌──────────────┐
│  │  Speaking    │
│  ├──────────────┤
│  │ • Id (PK)    │
│  │ • ExamId     │
│  └──────────────┘
│       │
│       │ 1:N
│       │
│       ▼
│  ┌──────────────┐
│  │SpeakingQuestion
│  ├──────────────┤
│  │ • Id (PK)    │
│  │ • SpeakingId │
│  └──────────────┘
│
└─────────────────────────────────────────────────────────────────┘


┌─────────────────────────────────────────────────────────────────┐
│                    GRAMMAR & VOCABULARY                         │
├─────────────────────────────────────────────────────────────────┤
│
│  ┌──────────────┐         ┌──────────────┐
│  │  Grammar     │         │Vocabulary    │
│  ├──────────────┤         ├──────────────┤
│  │ • Id (PK)    │         │ • Id (PK)    │
│  │ • CourseId   │         │ • CourseId   │
│  │ • Name       │         │ • Name       │
│  │ • Content    │         │ • Content    │
│  │ • Type       │         │ • Romaji     │
│  └──────────────┘         │ • Meaning    │
│       │                   └──────────────┘
│       │
│   1:N │
│       │
│       ▼
│  ┌──────────────┐
│  │GrammarDetail │
│  ├──────────────┤
│  │ • Id (PK)    │
│  │ • GrammarId  │
│  │ • Details    │
│  └──────────────┘
│
└─────────────────────────────────────────────────────────────────┘


┌─────────────────────────────────────────────────────────────────┐
│                   QUESTIONS & PROGRESS                          │
├─────────────────────────────────────────────────────────────────┤
│
│  ┌──────────────┐
│  │  Question    │
│  ├──────────────┤
│  │ • Id (PK)    │
│  │ • Type       │
│  │ • Content    │
│  │ • Difficulty │
│  │ • Category   │
│  └──────────────┘
│
│  ┌──────────────┐
│  │   Progress   │
│  ├──────────────┤
│  │ • Id (PK)    │
│  │ • StudentId  │
│  │ • CourseId   │
│  │ • Progress % │
│  │ • LastUpdate │
│  └──────────────┘
│
│  ┌──────────────┐
│  │MaterialSubmission
│  ├──────────────┤
│  │ • Id (PK)    │
│  │ • StudentId  │
│  │ • MaterialId │
│  │ • SubmitDate │
│  │ • Grade      │
│  └──────────────┘
│
└─────────────────────────────────────────────────────────────────┘
```

## 📋 Key Entities & Fields

### User Management

#### **users** table
| Column | Type | Properties |
|--------|------|-----------|
| Id | UNIQUEIDENTIFIER | Primary Key |
| Email | VARCHAR(255) | Unique, Required |
| PasswordHash | NVARCHAR(MAX) | Required |
| Status | INT | 0: Pending, 1: Email verified, 2: Awaiting approval, 3: Active, -1: Rejected |
| CreatedAt | DATETIME | Timestamp |

#### **lecturers** table
| Column | Type | Properties |
|--------|------|-----------|
| Id | UNIQUEIDENTIFIER | Primary Key (FK to users.Id) - One-to-One |
| FirstName | VARCHAR(100) | Optional |
| LastName | VARCHAR(100) | Optional |
| Expertise | VARCHAR(255) | Optional |
| AvtUrl | VARCHAR(500) | Avatar URL |
| Bio | NVARCHAR(MAX) | Optional |
| DateOfBirth | DATE | Optional |

#### **students** table
| Column | Type | Properties |
|--------|------|-----------|
| Id | UNIQUEIDENTIFIER | Primary Key (FK to users.Id) - One-to-One |
| FirstName | VARCHAR(100) | Optional |
| LastName | VARCHAR(100) | Optional |
| StudentCode | VARCHAR(50) | Unique identifier |
| Campus | VARCHAR(100) | Campus location |
| AvtUrl | VARCHAR(500) | Avatar URL |
| DateOfBirth | DATE | Optional |

#### **roles** table
| Column | Type | Properties |
|--------|------|-----------|
| RoleName | VARCHAR(50) | Primary Key |
| Description | VARCHAR(255) | Optional |

#### **user_roles** table (Many-to-Many)
| Column | Type | Properties |
|--------|------|-----------|
| UserId | UNIQUEIDENTIFIER | Foreign Key to users.Id |
| RoleName | VARCHAR(50) | Foreign Key to roles.RoleName |

---

### Courses & Classes

#### **course** table
| Column | Type | Properties |
|--------|------|-----------|
| Id | BIGINT | Primary Key (Auto-increment) |
| CourseName | VARCHAR(255) | Required |
| Description | NVARCHAR(MAX) | Optional |
| Code | VARCHAR(50) | Unique |
| Level | VARCHAR(50) | N5, N4, N3, N2 (JLPT levels) |
| Price | VARCHAR(50) | Optional |
| ImgUrl | VARCHAR(500) | Course image URL |
| Title | VARCHAR(255) | Optional |
| Duration | VARCHAR(50) | Course duration |

#### **class_course** table
| Column | Type | Properties |
|--------|------|-----------|
| Id | BIGINT | Primary Key (Auto-increment) |
| ClassName | VARCHAR(100) | Required |
| Semester | VARCHAR(50) | Required (e.g., "Spring 2024") |
| CourseId | BIGINT | Foreign Key to course.Id |
| LecturerId | UNIQUEIDENTIFIER | Foreign Key to lecturers.Id |

---

### Enrollment & Materials

#### **student_class** table (Composite Key)
| Column | Type | Properties |
|--------|------|-----------|
| StudentId | UNIQUEIDENTIFIER | Primary Key, Foreign Key to students.Id |
| ClassCourseId | BIGINT | Primary Key, Foreign Key to class_course.Id |
| EnrollDate | DATETIME | Enrollment timestamp |

#### **student_course** table (Composite Key)
| Column | Type | Properties |
|--------|------|-----------|
| StudentId | UNIQUEIDENTIFIER | Primary Key, Foreign Key to students.Id |
| CourseId | BIGINT | Primary Key, Foreign Key to course.Id |

#### **material** table
| Column | Type | Properties |
|--------|------|-----------|
| Id | BIGINT | Primary Key (Auto-increment) |
| Title | VARCHAR(255) | Required |
| Content | NVARCHAR(MAX) | Material content |
| LecturerId | UNIQUEIDENTIFIER | Foreign Key to lecturers.Id |

#### **class_material** table (Composite Key)
| Column | Type | Properties |
|--------|------|-----------|
| ClassCourseId | BIGINT | Primary Key, Foreign Key to class_course.Id |
| MaterialId | BIGINT | Primary Key, Foreign Key to material.Id |

---

### Content & Learning

#### **lesson** table
| Column | Type | Properties |
|--------|------|-----------|
| Id | BIGINT | Primary Key (Auto-increment) |
| CourseId | BIGINT | Foreign Key to course.Id |
| Name | VARCHAR(255) | Lesson name |
| Order | INT | Display order |

#### **vocabulary** table
| Column | Type | Properties |
|--------|------|-----------|
| Id | BIGINT | Primary Key (Auto-increment) |
| CourseId | BIGINT | Foreign Key to course.Id |
| Name | VARCHAR(100) | Vocabulary word |
| Romaji | VARCHAR(100) | Roman reading |
| Meaning | VARCHAR(255) | English translation |

#### **grammar** table
| Column | Type | Properties |
|--------|------|-----------|
| Id | BIGINT | Primary Key (Auto-increment) |
| CourseId | BIGINT | Foreign Key to course.Id |
| Name | VARCHAR(100) | Grammar pattern name |
| Content | NVARCHAR(MAX) | Grammar explanation |
| Type | VARCHAR(50) | Grammar type |

---

### Exams

#### **final_exam** table
| Column | Type | Properties |
|--------|------|-----------|
| Id | BIGINT | Primary Key (Auto-increment) |
| CourseId | BIGINT | Foreign Key to course.Id |
| Type | VARCHAR(50) | Exam type (FinalExamType enum) |

#### **middle_exam** table
| Column | Type | Properties |
|--------|------|-----------|
| Id | BIGINT | Primary Key (Auto-increment) |
| CourseId | BIGINT | Foreign Key to course.Id |

---

## 🔑 Relationships Summary

| Relationship | Type | Description |
|---|---|---|
| User ↔ Lecturer | 1:1 | Optional (if User has Lecturer role) |
| User ↔ Student | 1:1 | Optional (if User has Student role) |
| User ↔ Role | N:N | Many-to-Many via user_roles |
| Course ↔ ClassCourse | 1:N | One course has many classes |
| Lecturer ↔ ClassCourse | 1:N | One lecturer teaches many classes |
| Course ↔ Lesson | 1:N | One course has many lessons |
| Student ↔ ClassCourse | N:N | Many-to-Many via student_class |
| Student ↔ Course | N:N | Many-to-Many via student_course |
| ClassCourse ↔ Material | N:N | Many-to-Many via class_material |

---

## 📊 Sample Data Inserted by SQL Script

### Users (9 total)
- **Admin**: admin@fapanese.com
- **Lecturers** (3):
  - tanaka.yuki@fapanese.com (Grammar & Literature)
  - suzuki.haruka@fapanese.com (Pronunciation & Speaking)
  - yamamoto.takeshi@fapanese.com (Kanji & Writing)
- **Students** (5):
  - nguyenvana@fapanese.com (SV001)
  - tranthib@fapanese.com (SV002)
  - phamvanc@fapanese.com (SV003)
  - lethid@fapanese.com (SV004)
  - hoangvane@fapanese.com (SV005)

### Courses (4)
- JP-N5: Beginner Japanese (N5)
- JP-N4: Elementary Japanese (N4)
- JP-N3: Intermediate Japanese (N3)
- JP-N2: Advanced Japanese (N2)

### Classes (4)
- Class N5-001 (Tanaka, Spring 2024)
- Class N5-002 (Suzuki, Spring 2024)
- Class N4-001 (Tanaka, Spring 2024)
- Class N3-001 (Yamamoto, Summer 2024)

### Enrollments (5)
- Students 1, 2 → Class N5-001
- Students 3, 4 → Class N5-002
- Student 5 → Class N4-001

---

## ⚠️ Important Notes

1. **Password Hashing**: The SQL script uses placeholder hash values. Replace `$2a$11$abc123...` with actual BCrypt-hashed passwords.
2. **Email Uniqueness**: Each email must be unique across the system.
3. **User Status Codes**:
   - `-1`: Rejected
   - `0`: Pending (email not verified)
   - `1`: Email verified (not yet active)
   - `2`: Awaiting admin approval (Lecturers only)
   - `3`: Active and operational

4. **Roles**: The system supports at least: Admin, Lecturer, Student

5. **Foreign Keys**: All relationships use RESTRICT or CASCADE delete behaviors as defined in ApplicationDbContext.

---

## 🔗 File Location

- SQL Script: `sql_test_data.sql`
- Entity Models: `Models/Entities/`
- Context: `Data/ApplicationDbContext.cs`
