

using _4EPlatform.Application.Proto.TransactionProto;
using _4EPlatform.Application.Protos.JudgmentPermission;
using _4EPlatform.Application.Protos.TransactionTaskProto;

namespace _4EPlatform_API_Template.GrpClientsConfig
{
    public static class GrpcClients
    {


        public static void AddUserManagementGrpcClients(
            this IServiceCollection services,
            string UserManagmentUrl)
        {

            services.AddGrpcServiceClient<PermissionGroupingService.PermissionGroupingServiceClient>(UserManagmentUrl);
            services.AddGrpcServiceClient<UserProtoService.UserProtoServiceClient>(UserManagmentUrl);
        }

        public static void AddCommonGrpcClients(this IServiceCollection services, string url)
        {
            services.AddGrpcServiceClient<LookUpsService.LookUpsServiceClient>(url);

        }
        public static void AddNotificationsGrpcClients(this IServiceCollection services, string url)
        {
            services.AddGrpcServiceClient<ReceivedNotificationServices.ReceivedNotificationServicesClient>(url);

        }
        public static void AddTransactionGrpcClients(this IServiceCollection services, string url)
        {
            services.AddGrpcServiceClient<TransactionTaskProtoService.TransactionTaskProtoServiceClient>(url);
            services.AddGrpcServiceClient<TransactionProtoService.TransactionProtoServiceClient>(url);

        }
        public static void AddTaskRealtedStudyGrpcClients(this IServiceCollection services, string url)
        {
            services.AddGrpcServiceClient<TaskRealtedStudyProtoService.TaskRealtedStudyProtoServiceClient>(url);
            services.AddGrpcServiceClient<StudyPermissionProtoServies.StudyPermissionProtoServiesClient>(url);

        }
        public static void AddTaskRealtedCasesGrpcClients(this IServiceCollection services, string url)
        {
            services.AddGrpcServiceClient<TaskRealtedCasesrotoService.TaskRealtedCasesrotoServiceClient>(url);
            services.AddGrpcServiceClient<LegalPermissionProtoService.LegalPermissionProtoServiceClient>(url);


        }
        public static void AddBlogGrpcClients(this IServiceCollection services, string BlogManagmentUrl)
        {
            services.AddGrpcServiceClient<JudgmentPermissionProtoService.JudgmentPermissionProtoServiceClient>(BlogManagmentUrl);
        }

    }
}
