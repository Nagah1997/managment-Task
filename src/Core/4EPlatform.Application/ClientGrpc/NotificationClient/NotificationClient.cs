using _4EPlatform.Application.IClientGrpc.NotificationClient;


namespace _4EPlatform.Application.ClientGrpc.NotificationClient
{
    /// <summary>
    /// Queues notifications to be sent by <see cref="NotificationBackgroundService"/>,
    /// so the request returns without waiting on the user/notification services.
    /// </summary>
    public class NotificationClient : INotificationClient
    {
        private readonly NotificationQueue _queue;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Guid _loggedInUserId;

        public NotificationClient(NotificationQueue queue, IHttpContextAccessor httpContextAccessor)
        {
            _queue = queue;
            _httpContextAccessor = httpContextAccessor;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
        }

        public System.Threading.Tasks.Task SendDynamicNotifications(DynamicNotificationsRequest request)
        {
            Enqueue(new List<DynamicNotificationsRequest> { request }, isBatch: false);
            return System.Threading.Tasks.Task.CompletedTask;
        }

        public System.Threading.Tasks.Task SendDynamicNotificationsList(IReadOnlyCollection<DynamicNotificationsRequest> requests)
        {
            if (requests == null || requests.Count == 0)
                return System.Threading.Tasks.Task.CompletedTask;

            Enqueue(requests.ToList(), isBatch: true);
            return System.Threading.Tasks.Task.CompletedTask;
        }

        private void Enqueue(IReadOnlyCollection<DynamicNotificationsRequest> requests, bool isBatch)
        {
            var headers = _httpContextAccessor.HttpContext?.Request.Headers;
            _queue.Enqueue(new NotificationWorkItem(
                requests,
                isBatch,
                _loggedInUserId,
                headers?["Authorization"].ToString(),
                headers?["Accept-Language"].ToString()));
        }

    }
}
