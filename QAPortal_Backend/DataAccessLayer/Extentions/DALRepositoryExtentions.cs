using Microsoft.Extensions.DependencyInjection;
using QAPortal_Backend.DataAccessLayer.Interfaces;
using QAPortal_Backend.DataAccessLayer.Repositories;

namespace QAPortal_Backend.DataAccessLayer.Extensions 
{
    public static class DalRepositoryExtensions
    {
        public static IServiceCollection AddDalRepositories(this IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IApprovalRepository, ApprovalRepository>();
            services.AddScoped<IQuestionRepository, QuestionRepository>();
            services.AddScoped<IAnswerRepository, AnswerRepository>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            return services;
        }
    }
}
