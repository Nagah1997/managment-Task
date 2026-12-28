using _4EPlatform.Application.IClientGrpc.NotificationClient;
using _4EPlatform.Application.IClientGrpc.User;
using Microsoft.Extensions.Logging;
using Notification.Aggregator.Protos;
using System.Globalization;


namespace _4EPlatform.Application.ClientGrpc.NotificationClient
{
    /// <summary>
    /// Does the actual sending to the notification service. Used by <see cref="NotificationBackgroundService"/>,
    /// so it doesn't depend on HttpContext; the sender is passed in instead.
    /// </summary>
    public class NotificationSender
    {
        private const int WorkspaceKey = 2002;

        private readonly ILogger<NotificationSender> _logger;
        private readonly ReceivedNotificationServices.ReceivedNotificationServicesClient _notificationClient;
        private readonly IUserClient _userClient;

        public NotificationSender(
            ILogger<NotificationSender> logger,
            ReceivedNotificationServices.ReceivedNotificationServicesClient notificationClient,
            IUserClient userClient)
        {
            _logger = logger;
            _notificationClient = notificationClient;
            _userClient = userClient;
        }

        /// <summary>
        /// Sends a dynamic notification. Any failure is only logged and never thrown, so a notification can never break the main operation.
        /// </summary>
        public async System.Threading.Tasks.Task SendDynamicNotifications(DynamicNotificationsRequest request, Guid senderId)
        {
            try
            {
                _logger.LogInformation(
                    "Sending notification. ActionType: {ActionType}, CardType: {CardType}, Receivers requested: {Requested}, SenderId: {SenderId}",
                    request.ActionType, request.CardType, request.ReceiversIds.Count, senderId);

                var users = await _userClient.GetUsersByIds(request.ReceiversIds.ToList());
                if (users == null || users.Count == 0)
                {
                    _logger.LogWarning(
                        "Notification skipped, no receivers found. ActionType: {ActionType}, Receivers requested: {Requested}",
                        request.ActionType, request.ReceiversIds.Count);
                    return;
                }
                
                _logger.LogInformation("Found {UsersCount} users for notification", users.Count);

                var grpcRequest = new SendDynamicNotificationsRequest
                {
                    CardType = request.CardType,
                    ActionType = request.ActionType,
                    SenderId = senderId.ToString(),
                    SendSignalR = true,
                    Date = request.Date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                    ActionUrl = request.ActionUrl ?? string.Empty,
                    ReportTitle = request.ReportTitle ?? string.Empty,
                    WorkspaceKey = WorkspaceKey,
                };

                grpcRequest.Receivers.AddRange(users.Select(u => new ReceiversProto
                {
                    ReceiverId = u.UserId,
                    ReceiverEmail = u.Email ?? string.Empty
                }));

                grpcRequest.DynamicFields.AddRange(request.DynamicFields.Select(f => new DynamicFieldProto
                {
                    FieldTitle = f.FieldTitle,
                    FieldValue = f.FieldValue ?? string.Empty
                }));

                await _notificationClient.SendDynamicNotificationsAsync(grpcRequest);

                _logger.LogInformation(
                    "Notification sent ActionType: {ActionType}, Receivers: {Receivers}",
                    request.ActionType, users.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while sending notification. ActionType: {ActionType}", request.ActionType);
            }
        }


        public async System.Threading.Tasks.Task SendDynamicNotificationsList(
            IReadOnlyCollection<DynamicNotificationsRequest> requests, Guid senderId)
        {
            try
            {
                if (requests == null || requests.Count == 0)
                    return;

                _logger.LogInformation(
                    "Sending batch notifications. Requests: {Requests}, SenderId: {SenderId}",
                    requests.Count, senderId);

                var receiverIds = requests
                    .SelectMany(r => r.ReceiversIds)
                    .Distinct()
                    .ToList();

                var users = await _userClient.GetUsersByIds(receiverIds);

                if (users == null || users.Count == 0)
                {
                    _logger.LogWarning("Batch notification skipped, no receivers found. Requested: {Requested}", requests.Count);
                    return;
                }

                var usersById = users
                    .Where(u => !string.IsNullOrWhiteSpace(u.UserId))
                    .GroupBy(u => u.UserId.Trim(), StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(
                        g => g.Key,
                        g => g.First(),
                        StringComparer.OrdinalIgnoreCase);

                var grpcRequests = new List<SendDynamicNotificationsRequest>();

                foreach (var request in requests)
                {
                    var receivers = request.ReceiversIds
                         .Where(id => !string.IsNullOrWhiteSpace(id))
                         .Select(id => id.Trim())
                         .Distinct(StringComparer.OrdinalIgnoreCase)
                         .Where(usersById.ContainsKey)
                         .Select(id => usersById[id])
                         .ToList();

                    if (receivers.Count == 0)
                        continue;

                    var grpcRequest = new SendDynamicNotificationsRequest
                    {
                        CardType = request.CardType,
                        ActionType = request.ActionType,
                        SenderId = senderId.ToString(),
                        SendSignalR = true,
                        Date = request.Date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                        ActionUrl = request.ActionUrl ?? string.Empty,
                        ReportTitle = request.ReportTitle ?? string.Empty,
                        WorkspaceKey = WorkspaceKey,
                    };

                    grpcRequest.Receivers.AddRange(receivers.Select(u =>
                        new ReceiversProto
                        {
                            ReceiverId = u.UserId,
                            ReceiverEmail = u.Email ?? string.Empty
                        }));

                    grpcRequest.DynamicFields.AddRange(
                        request.DynamicFields.Select(f =>
                            new DynamicFieldProto
                            {
                                FieldTitle = f.FieldTitle,
                                FieldValue = f.FieldValue ?? string.Empty
                            }));

                    grpcRequests.Add(grpcRequest);
                }

                if (grpcRequests.Count == 0)
                {
                    _logger.LogWarning("Batch notification skipped, no matching receivers in any request.");
                    return;
                }

                var grpcListRequest = new SendDynamicNotificationsListRequest();
                grpcListRequest.Requests.AddRange(grpcRequests);

                var response = await _notificationClient
                    .SendDynamicNotificationsListAsync(grpcListRequest);

                _logger.LogInformation(
                    "Batch notification completed. Requested: {Requested}, Sent: {Sent}, Failed: {Failed}",
                    requests.Count,
                    response.SuccessCount,
                    response.FailureCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while sending batch notifications.");
            }
        }
    }
}