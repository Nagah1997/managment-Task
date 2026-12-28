
using ControlPanel.UserManagement.Protos;

namespace _4EPlatform.Application.IClientGrpc.User
{
    public interface IUserClient
    {
        public Task<List<ResponseGetUserById>> GetUsersByIds(List<string> userIds);

    }
}
