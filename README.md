# Fapanese ASP.NET Core MVC

Fapanese la nen tang hoc tieng Nhat truc tuyen duoc xay dung bang ASP.NET Core MVC. Du an ket hop noi dung bai hoc, lop hoc, tai lieu, bai tap, lich hoc ca nhan, luyen noi, flashcard, tong on/de thi va cac tinh nang AI ho tro hoc tap.

Ung dung hien tai chay theo mo hinh MVC + REST API:

- MVC/Razor Views render giao dien web.
- JavaScript tren View goi REST API bang JWT token luu trong `localStorage`.
- EF Core quan ly database SQL Server.
- Swagger UI tai `/swagger` cho Admin xem tai lieu API.
- Groq duoc dung chung cho AI chat, giai thich bai tap/ngu phap, speech-to-text va text-to-speech.

## Muc Tieu

- Ho tro hoc vien hoc tieng Nhat theo khoa hoc, bai hoc va tung phan bai.
- Cho giang vien quan ly lop, giao tai lieu, giao bai tap, cham bai nop va quan ly noi dung hoc tap.
- Cho admin quan tri user, course, class, lecturer approval va API docs.
- Ca nhan hoa lich hoc cho tung student dua tren cac lop dang tham gia va deadline bai tap.
- Tich hop AI de giai thich cau hoi, ngu phap, tao vi du tu vung, danh gia noi/doc va hoi thoai luyen tap.

## Cong Nghe Su Dung

### Backend

- .NET 9 / ASP.NET Core MVC
- ASP.NET Core Web API
- Entity Framework Core 9
- SQL Server
- JWT Bearer Authentication
- BCrypt.Net-Next cho hash password
- AutoMapper
- Swashbuckle / Swagger OpenAPI
- MailKit SMTP cho OTP/email
- ClosedXML cho import Excel
- CloudinaryDotNet cho upload file/cloud image, co fallback luu local

### Frontend

- Razor Pages / MVC Views (`.cshtml`)
- Tailwind CSS qua CDN/class utility trong view
- Bootstrap, jQuery va validation libs trong `wwwroot/lib`
- JavaScript vanilla cho flow auth, dashboard, class, material, quiz, speaking, overview
- Custom toast, alert va confirm dialog trong `_Layout.cshtml`

### AI / Speech

- Groq OpenAI-compatible API cho chat completion
- Groq Whisper endpoint cho speech-to-text
- Groq audio speech endpoint cho text-to-speech
- FFmpeg optional de convert audio upload ve WAV truoc khi STT
- Cau hinh fallback cho OpenAI/Azure OpenAI con ton tai trong service, nhung provider mac dinh hien tai la Groq

## Cau Truc Thu Muc

```text
Fapanese-ASPNetCoreMVC/
  Controllers/
    Api/                 REST API cho auth, user, course, lesson, class, material, AI...
    Mvc/                 MVC controller tra ve Razor Views
  Data/
    ApplicationDbContext.cs
    Migrations/          EF Core migrations
  Helpers/               Helper parse Excel, tien ich dung chung
  Mappings/              AutoMapper profile
  Models/
    DTOs/                Request/Response models
    Entities/            EF Core entity models
    Enums/               Enum nghiep vu
  Services/
    Interfaces/          Service contracts
    Implementations/     Business logic va tich hop external services
  Views/                 Razor UI theo module
  wwwroot/
    css, js, images      Static assets
    uploads/             File upload local fallback
  Program.cs             DI, auth, route, Swagger, seed data
  appsettings.json       Cau hinh app
```

## Kien Truc Hoat Dong

1. User truy cap MVC route, vi du `/courses`, `/class`, `/admin`.
2. Razor View duoc render nhu HTML shell.
3. JavaScript doc token/user tu `localStorage`.
4. JavaScript goi API `/api/...` voi header `Authorization: Bearer <token>`.
5. API controller validate role bang `[Authorize]`.
6. Controller goi service.
7. Service thao tac EF Core `ApplicationDbContext`.
8. Response tra ve dang `ApiResponse<T>` hoac object JSON rieng voi mot so API AI.

## Authentication Va Authorization

### Login / Register

- Dang ky: `POST /api/auth/register`
- Dang nhap: `POST /api/auth/login`
- Refresh token: `POST /api/auth/refresh`
- Logout: `POST /api/auth/logout`
- Gui OTP: `POST /api/auth/send-otp`
- Xac thuc OTP: `POST /api/auth/verify-otp`
- Quen mat khau: `POST /api/auth/forgot-password`
- Dat lai mat khau: `POST /api/auth/reset-password`

Password duoc hash bang BCrypt. JWT gom role claim dang `ROLE_ADMIN`, `ROLE_LECTURER`, `ROLE_STUDENT` de phu hop voi `[Authorize(Roles = "...")]`.

### User Status

Bang `users.status` dung de dieu khien trang thai tai khoan:

- `-1`: bi tu choi
- `0`: dang ky nhung chua xac thuc email
- `1`: da xac thuc email nhung chua active
- `2`: lecturer da xac thuc, dang cho admin duyet
- `3`: active, co the dang nhap binh thuong

Hien tai student dang ky duoc gan status active, lecturer dang ky can admin duyet.

### Roles

Seed data tao 3 role:

- `ADMIN`
- `LECTURER`
- `STUDENT`

JWT se them prefix `ROLE_` khi tao claim.

## Flow Theo Tung Role

### Guest

Guest la nguoi chua dang nhap.

Co the:

- Xem trang chu
- Xem danh sach khoa hoc
- Xem chi tiet khoa hoc/bai hoc public neu UI cho phep
- Xem bang chu cai
- Dang ky tai khoan student/lecturer
- Dang nhap, quen mat khau, xac thuc OTP

Khong the:

- Vao dashboard admin/lecturer
- Quan ly class, material, question
- Xem lop hoc ca nhan
- Nop bai
- Cham diem

### Student

Student la hoc vien.

Flow chinh:

1. Dang ky/dang nhap.
2. Vao `/class` de xem lop dang tham gia.
3. Vao chi tiet lop de xem sinh vien, tai lieu, bai nop/thong ke theo quyen hien co.
4. Xem tai lieu duoc giao qua `class_material`.
5. Chi nop bai voi material co type `ASSIGNMENT`.
6. Xem lich hoc ca nhan o `/schedule`.
7. Lich hoc gom lich cua tat ca class student tham gia va deadline bai tap.
8. Hoc tu vung, ngu phap, quiz trong bai hoc.
9. Luyen flashcard: click card de hien nghia, danh dau da biet/chua biet/bo qua.
10. Lam middle/final exam, speaking/overview part.
11. Dung AI de xem vi du, giai thich cau hoi, giai thich ngu phap, luyen noi.
12. Cap nhat profile/avatar va danh sach yeu thich.

Trang lien quan:

- `/class`
- `/class/detail/{id}`
- `/schedule`
- `/courses`
- `/course/detail/{id}`
- `/course/lesson/{lessonId}?partId={partId}`
- `/vocabulary`
- `/vocabulary/practice`
- `/grammar`
- `/overview`
- `/overview/part/{id}`
- `/speaking/test`
- `/profile`
- `/favorites`
- `/ai-chat`

### Lecturer

Lecturer la giang vien. Tai khoan lecturer moi dang ky co status `2`, can admin duyet truoc khi dang nhap.

Flow chinh:

1. Dang ky lecturer.
2. Cho admin duyet trong dashboard admin.
3. Dang nhap sau khi status = `3`.
4. Vao `/admin` de quan ly cac noi dung lecturer duoc phep.
5. Quan ly ngu phap, tu vung, cau hoi, tong on/de thi.
6. Quan ly lop hoc theo quyen API: tao/sua lop, them/xoa sinh vien, import sinh vien tu Excel.
7. Tao kho material cua minh.
8. Giao material vao lop qua bang trung gian `class_material`.
9. Chon type material:
   - `1` / `RESOURCE`: tai lieu hoc tap
   - `2` / `ASSIGNMENT`: bai tap can nop
10. Dat deadline khi giao bai tap.
11. Xem bai nop cua sinh vien.
12. Cham diem/feedback bai nop.
13. Xem lich day rieng tai `/schedule`.
14. Dung AI de giai thich noi dung va ho tro luyen noi/kiem tra.

Lecturer khong duoc quan ly:

- Student management page cua admin
- Lecturer management page cua admin
- Course management page cua admin
- API Docs
- Phe duyet user

Trang lien quan:

- `/admin`
- `/admin/grammar`
- `/admin/vocabulary`
- `/question`
- `/admin/exams`
- `/class`
- `/class/detail/{id}`
- `/materials`
- `/schedule`

### Admin

Admin la role quan tri cao nhat.

Flow chinh:

1. Dang nhap bang account seed hoac account admin trong database.
2. Vao `/admin`.
3. Xem dashboard tong quan: tong sinh vien, giang vien, khoa hoc, lop hoc.
4. Duyet/huy user lecturer dang cho duyet.
5. Quan ly sinh vien.
6. Quan ly giang vien.
7. Quan ly khoa hoc.
8. Quan ly lop hoc.
9. Quan ly noi dung hoc tap nhu lecturer: ngu phap, tu vung, cau hoi, tong on/de thi.
10. Mo API Docs tai `/swagger` trong tab moi.

Trang admin:

- `/admin`
- `/admin/students`
- `/admin/lecturers`
- `/admin/courses`
- `/admin/classes`
- `/admin/grammar`
- `/admin/vocabulary`
- `/admin/lesson-parts`
- `/admin/exams`
- `/swagger`

## Module Tinh Nang

### 1. Course / Lesson / Lesson Part

Khoa hoc gom nhieu lesson. Lesson gom cac part:

- `VOCABULARY`
- `GRAMMAR`
- `QUIZ`

UI khoa hoc hien banner theo ma khoa hoc:

- `JPD113` -> `wwwroot/images/jpd113.png`
- `JPD123` -> `wwwroot/images/jpd123.png`
- `JPD133` -> `wwwroot/images/jpd133.png`

API chinh:

- `GET /api/courses`
- `GET /api/courses/{id}`
- `GET /api/courses/code/{code}`
- `POST /api/courses` Admin
- `PUT /api/courses/{id}` Admin
- `DELETE /api/courses/{id}` Admin
- `GET /api/lessons/course/{courseId}`
- `GET /api/lesson-parts/lesson/{lessonId}`

### 2. Vocabulary

Tu vung gan voi `LessonPart`.

Tinh nang:

- Xem danh sach tu vung theo bai/part
- Flashcard practice
- Yeu thich tu vung tren local storage
- AI tao vi du tu vung
- Admin/Lecturer CRUD tu vung
- Import tu vung tu Excel

API chinh:

- `GET /api/vocabularies`
- `GET /api/vocabularies/lesson/{lessonId}`
- `GET /api/vocabularies/lesson-part/{lessonPartId}`
- `POST /api/vocabularies/by-ids`
- `POST /api/vocabularies` Admin/Lecturer
- `PUT /api/vocabularies/{id}` Admin/Lecturer
- `DELETE /api/vocabularies/{id}` Admin/Lecturer
- `POST /api/vocabularies/import-excel` Admin/Lecturer

### 3. Grammar

Ngu phap gan voi `LessonPart`, co `GrammarDetail`.

Tinh nang:

- Xem ngu phap theo lesson part
- AI giai thich ngu phap trong bai hoc
- Admin/Lecturer CRUD ngu phap va chi tiet
- Import ngu phap tu Excel

API chinh:

- `GET /api/grammars`
- `GET /api/grammars/lesson-part/{lessonPartId}`
- `POST /api/grammars` Admin/Lecturer
- `PUT /api/grammars/{id}` Admin/Lecturer
- `DELETE /api/grammars/{id}` Admin/Lecturer
- `POST /api/grammars/details` Admin/Lecturer
- `POST /api/grammars/import-excel` Admin/Lecturer

### 4. Questions / Quiz

Question ho tro:

- Multiple choice
- Fill in blank
- True/false

Question co the gan lesson part, final exam va middle exam.

Tinh nang:

- Lam quiz theo lesson part
- Submit dap an va tinh diem
- AI giai thich cau hoi/dap an
- Admin/Lecturer quan ly ngan hang cau hoi
- Import question tu Excel

API chinh:

- `GET /api/questions`
- `GET /api/questions/lesson-part/{lessonPartId}`
- `POST /api/questions/lesson-part/{lessonPartId}/submit`
- `POST /api/questions/submit-by-ids`
- `POST /api/questions` Admin/Lecturer
- `PUT /api/questions/{id}` Admin/Lecturer
- `DELETE /api/questions/{id}` Admin/Lecturer
- `POST /api/questions/import-excel` Admin/Lecturer

### 5. Overview / Tong On / De Thi

Overview gom cac part:

- `EXAM`
- `SPEAKING`
- `QUIZ`
- `MIDDLE_EXAM`
- `FINAL_EXAM`

Tinh nang:

- Hien thi cac phan tong on theo course/overview
- Lam de giua ky/cuoi ky
- Lam speaking part
- AI cham noi/doc va phan tich bai noi
- Admin/Lecturer quan ly tong on/de thi tai `/admin/exams`

API chinh:

- `GET /api/overviews`
- `GET /api/overview-parts`
- `GET /api/exams/middle`
- `GET /api/exams/final`
- `POST /api/exams/middle/{id}/submit`
- `POST /api/exams/final/{id}/submit`
- CRUD exam Admin/Lecturer

### 6. Speaking / Interview / AI Chat

Tinh nang:

- AI Chat page `/ai-chat`
- Speaking practice
- Speech-to-text audio upload
- Text-to-speech audio response
- AI feedback cho cau tra loi noi
- Interview mode voi phan hoi bang tieng Viet va doan tieng Nhat duoc danh dau `[JA:...:JA]`

API chinh:

- `POST /api/ai/chat`
- `POST /api/ai/exercise-help`
- `POST /api/ai/explain-exam`
- `POST /api/ai/grammar-explain`
- `POST /api/ai/vocab-example`
- `POST /api/ai/evaluate-text-answer`
- `POST /api/ai/full-grade-speaking`
- `POST /api/ai/transcribe`
- `POST /api/ai/tts`
- `POST /api/interview/stt`
- `POST /api/interview/chat`
- `POST /api/interview/tts/{mode}`
- `POST /api/interview/interact`

### 7. Class / Student / Schedule

ClassCourse dai dien lop hoc cu the theo course, semester, lecturer.

Tinh nang:

- Admin/Lecturer tao/sua/xoa class
- Gan lecturer va course cho class
- Quan ly schedule nhieu buoi: day of week, start time, end time, note
- Them/xoa sinh vien khoi lop
- Import sinh vien vao lop tu Excel
- Student xem lop dang tham gia
- Lecturer xem lop minh day
- Schedule page ca nhan hoa:
  - Student: lich cua tat ca lop dang hoc + deadline assignment
  - Lecturer: lich cac lop dang day

API chinh:

- `GET /api/classes` Admin/Lecturer
- `GET /api/classes/my` Lecturer
- `GET /api/classes/{id}`
- `POST /api/classes` Admin/Lecturer
- `PUT /api/classes/{id}` Admin/Lecturer
- `DELETE /api/classes/{id}` Admin/Lecturer
- `GET /api/classes/{id}/students`
- `POST /api/classes/{id}/students/{studentId}` Admin/Lecturer
- `POST /api/classes/{id}/students/import` Admin/Lecturer
- `DELETE /api/classes/{id}/students/{studentId}` Admin/Lecturer
- `GET /api/students/{id}/classes`

### 8. Material / Assignment / Submission

Material la kho tai lieu/bai tap do lecturer tao. Material khong gan truc tiep `class_course_id`; viec giao cho lop thong qua bang trung gian `class_material`.

Material type:

- `RESOURCE = 1`: tai lieu duoc giao
- `ASSIGNMENT = 2`: bai tap can nop

Flow:

1. Lecturer tao material, co the upload file tu may tinh.
2. Lecturer gan material vao class qua `class_material`.
3. Co the dat deadline khi assign.
4. Student trong class thay material duoc giao.
5. Tab bai nop chi hien material type `ASSIGNMENT`.
6. Student nop text/link/file theo assignment.
7. Lecturer xem submission va cham diem/feedback.

API chinh:

- `GET /api/materials/lecturer/{lecturerId}`
- `GET /api/materials/{id}`
- `POST /api/materials` Admin/Lecturer
- `PUT /api/materials/{id}` Admin/Lecturer
- `GET /api/materials/class/{classCourseId}`
- `GET /api/materials/class/{classCourseId}/available` Admin/Lecturer
- `POST /api/materials/class/{classCourseId}/assign/{materialId}` Admin/Lecturer
- `DELETE /api/materials/class/{classCourseId}/assign/{materialId}` Admin/Lecturer
- `POST /api/material-submissions`
- `GET /api/material-submissions/class/{classId}/material/{materialId}` Admin/Lecturer
- `PUT /api/material-submissions/{id}/grade` Admin/Lecturer
- `GET /api/material-submissions/student/{studentId}`

### 9. File Upload

Upload API dung cho avatar, material va cac file import.

- `POST /api/files/upload`
- `POST /api/files/upload-image`
- `POST /api/files/upload-file`
- `GET /api/files/download`

Cloudinary duoc uu tien neu cau hinh hop le. Neu Cloudinary fail, service fallback ve `wwwroot/uploads`.

### 10. Notification

Notification entity gan voi user. UI co icon chuong tren navbar. API notification phuc vu doc danh sach, dem unread va mark read.

### 11. Alphabet

Trang `/alphabet` hien bang chu cai tieng Nhat. Entity `CharacterEntity` luu group/romaji/kana/basic info.

## API Docs

Swagger UI:

```text
http://localhost:5000/swagger
```

Chi Admin duoc truy cap Swagger. Muc API Docs trong dashboard admin mo `/swagger` trong tab moi.

Neu Swagger bao loi voi upload file, kiem tra cac endpoint `IFormFile` phai dung pattern:

```csharp
[Consumes("multipart/form-data")]
public async Task<IActionResult> Upload(IFormFile file)
```

Khong dung `[FromForm] IFormFile file` truc tiep trong action neu Swashbuckle bao `SwaggerGeneratorException`.

## Database

Database mac dinh:

```json
"DefaultConnection": "Server=localhost;Database=FapaneseDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;"
```

DbContext: `Data/ApplicationDbContext.cs`

Entity nhom chinh:

- Auth/User: `User`, `Role`, `Permission`, `UserRole`, `OtpToken`, `InvalidatedToken`
- Profile: `Student`, `Lecturer`
- Hoc tap: `Course`, `Lesson`, `LessonPart`, `LessonSubPart`, `Vocabulary`, `Grammar`, `GrammarDetail`, `Question`
- Tong on/de thi: `Overview`, `OverviewPart`, `FinalExam`, `MiddleExam`
- Speaking: `SpeakingExam`, `Speaking`, `SpeakingQuestion`
- Lop hoc: `ClassCourse`, `ClassSchedule`, `StudentClass`, `StudentCourse`, `Progress`
- Tai lieu/bai tap: `Material`, `ClassMaterial`, `MaterialSubmission`
- He thong: `Notification`, `CharacterEntity`

Migration hien co:

- `InitialCreate`
- `AddCreatedAtToUser`
- `AddStudentCampus`
- `AddClassOnlineNotifications`
- `AddClassSchedules`
- `AddClassCourseIdToMaterial`
- `DropClassCourseIdFromMaterial`

Luu y: Material da chuyen sang phan lop thong qua `class_material`; khong dung `class_course_id` truc tiep tren bang `material`.

## Seed Data

`Program.cs` tu dong chay migration va seed khi app start.

Seed gom:

- Permissions: `READ_USER`, `WRITE_USER`, `MANAGE_COURSE`
- Roles: `ADMIN`, `LECTURER`, `STUDENT`
- Admin account tu config `AdminAccount`
- Mot so speaking question practice

Mac dinh:

```text
Email: admin@fapanese.com
Password: Admin@123456
```

Nen doi mat khau/admin seed khi deploy.

## Cau Hinh Moi Truong

Khuyen nghi khong commit secret that vao `appsettings.json`. Dung environment variables hoac .NET User Secrets.

### JWT

```text
Jwt__SignerKey
Jwt__ValidDuration
Jwt__RefreshableDuration
```

### Database

```text
ConnectionStrings__DefaultConnection
```

### Mail

```text
Mail__Host
Mail__Port
Mail__Username
Mail__Password
Mail__FromEmail
Mail__FromName
```

### Groq

```text
AI__Provider=Groq
Groq__Endpoint=https://api.groq.com/openai/v1
Groq__ApiKey=<your-groq-api-key>
Groq__Model=llama-3.1-8b-instant
Groq__SpeechToTextModel=whisper-large-v3-turbo
Groq__TextToSpeechModel=canopylabs/orpheus-v1-english
Groq__TextToSpeechVoice=tara
```

Service cung doc cac bien:

```text
GROQ_API_KEY
Groq__ApiKey
```

### Cloudinary

```text
Cloudinary__CloudName
Cloudinary__ApiKey
Cloudinary__ApiSecret
```

## Cach Chay Local

Yeu cau:

- .NET SDK 9
- SQL Server local
- FFmpeg optional neu muon STT nhan nhieu dinh dang audio
- Groq API key neu dung AI/STT/TTS

Lenh chay:

```powershell
cd "C:\Users\CONG NHAT\Downloads\Fapanese\Fapanese-ASPNetCoreMVC"
dotnet restore
dotnet ef database update
dotnet run --urls "http://localhost:5000"
```

Mo trinh duyet:

```text
http://localhost:5000
```

Kiem tra build khong dung output dang bi app lock:

```powershell
dotnet build ".\Fapanese.csproj" -o "..\build-check-output"
```

Neu gap loi:

```text
Unable to copy apphost.exe to bin\Debug\net9.0\Fapanese.exe
```

Nghia la `Fapanese.exe` dang chay. Hay stop process dang giu port 5000 hoac build ra output rieng nhu lenh tren.

## Import Excel

### Grammar

Trang:

```text
/admin/grammar
```

Endpoint:

```text
POST /api/grammars/import-excel
```

Can multipart form:

- `file`: file `.xlsx`
- `lessonPartId`: id cua lesson part

File mau da tao trong workspace:

```text
C:\Users\CONG NHAT\Downloads\Fapanese\outputs\grammar-import-template\grammar_import_template.xlsx
```

### Vocabulary

Trang:

```text
/admin/vocabulary
```

Endpoint:

```text
POST /api/vocabularies/import-excel
```

Can multipart form:

- `file`: file `.xlsx`
- `lessonPartId`: id cua lesson part

File mau da tao trong workspace:

```text
C:\Users\CONG NHAT\Downloads\Fapanese\outputs\vocabulary-import-template\vocabulary_import_template.xlsx
```

### Questions

Endpoint:

```text
POST /api/questions/import-excel
```

Cot Excel tham khao:

- `Content`
- `Category`
- `QuestionType`
- `OptionA`
- `OptionB`
- `OptionC`
- `OptionD`
- `CorrectAnswer`
- `FillAnswer`

### Import Student Vao Class

Endpoint:

```text
POST /api/classes/{id}/students/import
```

Can multipart form:

- `file`: `.xlsx`

File mau trong project:

```text
sample_import_students_class_1.xlsx
```

## Cac Route MVC Quan Trong

Public/hoc tap:

- `/`
- `/courses`
- `/course/detail/{id}`
- `/course/lesson/{lessonId}?partId={partId}`
- `/vocabulary`
- `/vocabulary/practice`
- `/grammar`
- `/alphabet`
- `/overview`
- `/overview/part/{id}`
- `/speaking/test`
- `/ai-chat`

Auth/user:

- `/auth/login`
- `/auth/register`
- `/auth/forgot-password`
- `/auth/verify-otp`
- `/profile`
- `/favorites`

Class/material/schedule:

- `/class`
- `/class/detail/{id}`
- `/materials`
- `/schedule`

Admin/Lecturer:

- `/admin`
- `/admin/students`
- `/admin/lecturers`
- `/admin/courses`
- `/admin/classes`
- `/admin/grammar`
- `/admin/vocabulary`
- `/admin/lesson-parts`
- `/admin/exams`
- `/swagger`

## Quyen Truy Cap Tom Tat

| Module | Guest | Student | Lecturer | Admin |
| --- | --- | --- | --- | --- |
| Trang chu/khoa hoc public | Yes | Yes | Yes | Yes |
| Dang ky/dang nhap | Yes | Yes | Yes | Yes |
| Hoc bai/quiz/flashcard | Limited | Yes | Yes | Yes |
| Lop hoc ca nhan | No | Yes | Yes | Yes |
| Lich hoc ca nhan | No | Yes | Yes | Yes |
| Xem tai lieu lop | No | Yes | Yes | Yes |
| Nop assignment | No | Yes | No | No |
| Cham bai nop | No | No | Yes | Yes |
| Quan ly tu vung/ngu phap/cau hoi | No | No | Yes | Yes |
| Quan ly tong on/de thi | No | No | Yes | Yes |
| Quan ly course | No | No | No | Yes |
| Quan ly student/lecturer | No | No | No | Yes |
| Duyet lecturer | No | No | No | Yes |
| API Docs | No | No | No | Yes |

## Luong Du Lieu Chinh

### Student hoc va nop bai

```text
Student login
  -> /class
  -> GET /api/students/{id}/classes hoac /api/classes...
  -> /class/detail/{classId}
  -> GET /api/materials/class/{classId}?studentId={studentId}
  -> Loc material type ASSIGNMENT o tab bai nop
  -> POST /api/material-submissions
  -> Lecturer/Admin cham bang PUT /api/material-submissions/{id}/grade
```

### Lecturer giao tai lieu

```text
Lecturer login
  -> /materials hoac /class/detail/{id}
  -> POST /api/files/upload-file neu co file tu may tinh
  -> POST /api/materials tao material
  -> POST /api/materials/class/{classId}/assign/{materialId}?deadline=...
  -> Student trong lop nhin thay material qua class_material
```

### Admin duyet lecturer

```text
Lecturer register
  -> User status = 2
  -> Admin /admin
  -> GET /api/users
  -> PUT /api/users/{id}/status?status=3 de duyet
  -> DELETE /api/users/{id} de huy yeu cau
```

### AI giai thich bai hoc

```text
Student/Lecturer click AI explain
  -> POST /api/ai/grammar-explain hoac /api/ai/exercise-help
  -> OpenAIService goi Groq chat/completions
  -> UI hien giai thich bang tieng Viet
```

### Speaking/STT/TTS

```text
User ghi am tren browser
  -> POST /api/ai/transcribe hoac /api/interview/stt
  -> SpeechToTextService convert audio bang FFmpeg neu can
  -> Groq audio/transcriptions
  -> AI feedback/chat
  -> POST /api/ai/tts hoac /api/interview/tts/{mode}
```

## Luu Y Bao Mat Va Van Hanh

- Khong commit API key, SMTP password, JWT signer key that vao repository.
- Nen rotate cac key neu da tung commit len remote.
- Dung `.NET user-secrets`, environment variables hoac secret manager khi deploy.
- Swagger da duoc bao ve boi Admin role.
- File upload nen gioi han kich thuoc va loai file khi deploy public.
- `wwwroot/uploads` la local fallback, can co chien luoc clean up neu su dung lau dai.
- CORS hien tai dang allow broad trong local; nen gioi han origin khi deploy production.

## Kiem Tra Nhanh Sau Khi Sua Code

```powershell
dotnet build ".\Fapanese.csproj" -o "..\build-check-output"
```

Checklist manual:

- Dang ky student thanh cong.
- Dang ky lecturer -> vao danh sach cho duyet.
- Admin duyet/huy lecturer.
- Student vao `/class` thay lop dang hoc.
- Student vao `/schedule` thay lich ca nhan va deadline assignment.
- Lecturer tao material, assign vao class.
- Student chi nop material type `ASSIGNMENT`.
- AI explain/flashcard/speaking hoat dong khi co Groq key.
- Admin mo `/swagger` trong tab moi.

## Tai Lieu Phu Trong Project

- `ENTITY_DIAGRAM.md`: mo ta entity va quan he chi tiet
- `PASSWORD_HASHING_GUIDE.md`: huong dan hash password
- `TEST_DATA_SETUP_GUIDE.md`: huong dan setup du lieu test
- `sql_test_data.sql`, `sql_test_data_simplified.sql`, `test_class_data.sql`: script du lieu mau
"# Fapanese-ASP" 
"# Fapanese-ASP" 
