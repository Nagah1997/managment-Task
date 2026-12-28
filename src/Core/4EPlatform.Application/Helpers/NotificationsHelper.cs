using Notification.Aggregator.Protos;

namespace _4EPlatform.Application.Helpers
{
    public class NotificationsHelper
    {

        private readonly ReceivedNotificationServices.ReceivedNotificationServicesClient _receivedNotificationServicesClient;

        public NotificationsHelper(ReceivedNotificationServices.ReceivedNotificationServicesClient receivedNotificationServicesClient)
        {

            _receivedNotificationServicesClient = receivedNotificationServicesClient;
        }

        public enum TaskNotificationType
        {
            AddTask,
            ReplaceTask,
            AssignmentTask,
            ReturnTask,
            TerminationAndReferral
        }
        private string GetActionUrl(TaskNotificationType? type, Guid id)
        {
            return type switch
            {
                TaskNotificationType.AddTask =>
                    $"/shared-cards/tasks/task-details/{id}",

                TaskNotificationType.ReplaceTask =>
                    $"/shared-cards/tasks/task-details/{id}",

                TaskNotificationType.AssignmentTask =>
                    $"/shared-cards/tasks/task-details/{id}",

                TaskNotificationType.ReturnTask =>
                    $"/shared-cards/tasks/task-details/{id}",

                TaskNotificationType.TerminationAndReferral =>
                    $"/shared-cards/tasks/task-details/{id}",

                _ => string.Empty
            };
        }

        public async Task<SendDynamicNotificationsResponse> sendNotification(NotificationsDTO DTO)
        {
            try
            {
                var requestNotification = new SendDynamicNotificationsRequest()
                {
                   
                    SenderId = DTO.SenderId,
                     CardType=4,
                    ActionUrl = GetActionUrl(DTO.ActionUrl, DTO.TaskId),
                    ReportTitle = "",
                    WorkspaceKey = 2002,
                    ActionType = (int)DTO.ActionType,
                    SendSignalR = true,
                    Date = DateTime.UtcNow.ToString(),
                };
                requestNotification.Receivers.AddRange(
                DTO.Receivers
               .Where(x => x.UserId != null || !string.IsNullOrEmpty(x.Email))
               .Select(x => new ReceiversProto
               {
                   ReceiverId = x.UserId?.ToString() ?? string.Empty,
                   ReceiverEmail = x.Email ?? string.Empty
               }));
                requestNotification.DynamicFields.AddRange(
                DTO.DynamicFields
              
               .Select(x => new DynamicFieldProto
               {
                   FieldTitle = x.FieldTitle,
                   FieldValue = x.FieldValue
               }));
                var response =  _receivedNotificationServicesClient.SendDynamicNotifications(requestNotification);


                return response;
            }
            catch
            {
                return new SendDynamicNotificationsResponse(); // return empty list
            }
        }
        public class NotificationsDTO
        {
            public CardType CardType { get; set; }
            public ActionType ActionType { get; set; }
            public string SenderId { get; set; }
            public TaskNotificationType? ActionUrl { get; set; }
            public Guid TaskId { get; set; }
            public List<Receivers> Receivers { get; set; } = new List<Receivers>();
            public List<DynamicFields> DynamicFields { get; set; } = new List<DynamicFields>();


        }
        public class Receivers
        {
            public Guid? UserId { get; set; }
            public string? Email { get; set; }

        }
        public class DynamicFields
        {

            public string? FieldValue { get; set; }
            public string? FieldTitle { get; set; }

        }





    }
}

