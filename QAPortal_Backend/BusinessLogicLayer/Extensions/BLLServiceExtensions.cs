using Microsoft.Extensions.DependencyInjection;
using QAPortal_Backend.BusinessLogicLayer.Services;
using QAPortal_Backend.BusinessLogicLayer.Interfaces;

namespace QAPortal_Backend.BusinessLogicLayer.Extensions
{
    public static class BllServiceExtensions
    {
        public static IServiceCollection AddBllServices(this IServiceCollection services)
        {
            // Register BLL services (Scoped lifetime for per-request scoping)
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IApprovalService, ApprovalService>();
            services.AddScoped<IQuestionService, QuestionService>();
            services.AddScoped<IAnswerService, AnswerService>();
            services.AddScoped<IBaseService, BaseService>();

            return services;
        }
    }
}
