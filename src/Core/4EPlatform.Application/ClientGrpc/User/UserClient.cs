using _4EPlatform.Application.IClientGrpc.User;
using ControlPanel.UserManagement.Protos;
using Microsoft.Extensions.Logging;

namespace _4EPlatform.Application.ClientGrpc.User
{

    public class UserClient : IUserClient
    {
        private readonly UserProtoService.UserProtoServiceClient _userProtoServiceClient;
        private readonly ILogger<UserClient> _logger;

        public UserClient(UserProtoService.UserProtoServiceClient userProtoServiceClient,
            ILogger<UserClient> logger

            )
        {
            _userProtoServiceClient = userProtoServiceClient;
            _logger = logger;

        }
        public async Task<List<ResponseGetUserById>> GetUsersByIds(List<string> userIds)
        {
            try
            {
                if (userIds == null || !userIds.Any())
                {
                    return new List<ResponseGetUserById>();
                }
                var usersByIdsResponse = await _userProtoServiceClient.GetListOfUsersAsync(new RequestedUserList
                {
                    UserId = { userIds }
                });
                var userClientDtos = usersByIdsResponse.UserData.ToList() ?? new List<ResponseGetUserById>();

                return userClientDtos;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                return new List<ResponseGetUserById>();

            }
        }


    }
}