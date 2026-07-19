using AutoMapper;
using Fapanese.Models.DTOs.Request;
using Fapanese.Models.DTOs.Response;
using Fapanese.Models.Entities;

namespace Fapanese.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User Mappings
            CreateMap<User, UserResponse>()
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.Student!.FirstName ?? src.Teacher!.FirstName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.Student!.LastName ?? src.Teacher!.LastName))
                .ForMember(dest => dest.AvtUrl, opt => opt.MapFrom(src => src.Student!.AvtUrl ?? src.Teacher!.AvtUrl))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.Student!.DateOfBirth ?? src.Teacher!.DateOfBirth))
                .ForMember(dest => dest.Roles, opt => opt.MapFrom(src => src.UserRoles.Select(ur => ur.RoleName).ToList()));

            CreateMap<UserRequest, User>();
            CreateMap<CreateStudentRequest, User>();

            // Course Mappings
            CreateMap<Course, CourseResponse>()
                .ForMember(dest => dest.LessonCount, opt => opt.MapFrom(src => src.Lessons.Count))
                .ForMember(dest => dest.OverviewCount, opt => opt.MapFrom(src => src.Overviews.Count));
            CreateMap<CourseRequest, Course>();

            // Lesson Mappings
            CreateMap<Lesson, LessonResponse>()
                .ForMember(dest => dest.LessonParts, opt => opt.MapFrom(src => src.LessonParts));
            CreateMap<LessonRequest, Lesson>();
            CreateMap<LessonPart, LessonPartSimpleResponse>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()));

            // Grammar Mappings
            CreateMap<Grammar, GrammarResponse>()
                .ForMember(dest => dest.GrammarDetails, opt => opt.MapFrom(src => src.GrammarDetails));
            CreateMap<GrammarRequest, Grammar>();
            CreateMap<GrammarDetail, GrammarDetailResponse>();
            CreateMap<GrammarDetailRequest, GrammarDetail>();

            // Vocabulary Mappings
            CreateMap<Vocabulary, VocabularyResponse>();
            CreateMap<VocabularyRequest, Vocabulary>();

            // Question Mappings
            CreateMap<Question, QuestionResponse>();
            CreateMap<QuestionRequest, Question>();

            // Speaking Mappings
            CreateMap<Speaking, SpeakingResponse>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()))
                .ForMember(dest => dest.SpeakingQuestions, opt => opt.MapFrom(src => src.SpeakingQuestions));
            CreateMap<SpeakingRequest, Speaking>();
            CreateMap<SpeakingQuestion, SpeakingQuestionResponse>();
            CreateMap<SpeakingQuestionRequest, SpeakingQuestion>();

            // Speaking Exam Mappings
            CreateMap<SpeakingExam, SpeakingExamResponse>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()))
                .ForMember(dest => dest.Speakings, opt => opt.MapFrom(src => src.Speakings));
            CreateMap<SpeakingExamRequest, SpeakingExam>();

            // Material Mappings
            CreateMap<Material, MaterialResponse>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()));
            CreateMap<MaterialRequest, Material>();

            // Overview Mappings
            CreateMap<Overview, OverviewResponse>()
                .ForMember(dest => dest.OverviewParts, opt => opt.MapFrom(src => src.OverviewParts));
            CreateMap<OverviewRequest, Overview>();
            CreateMap<OverviewPart, OverviewPartResponse>();
            CreateMap<OverviewPartRequest, OverviewPart>();

            // Exam Mappings
            CreateMap<FinalExam, FinalExamResponse>();
            CreateMap<FinalExamRequest, FinalExam>();
            CreateMap<MiddleExam, MiddleExamResponse>();
            CreateMap<MiddleExamRequest, MiddleExam>();

            // Class Course Mappings
            CreateMap<ClassCourse, ClassCourseResponse>();
            CreateMap<ClassCourseRequest, ClassCourse>();
        }
    }
}
