using _4EPlatform.Application.ClientGrpc.User;
using _4EPlatform.Application.IClientGrpc.Lookup;
using _4EPlatform.Application.LookupsProto.Protos;
using Microsoft.Extensions.Logging;

namespace _4EPlatform.Application.ClientGrpc.Lookup
{
    public class LookupClient : ILookupClient
    {
        private readonly LookUpsService.LookUpsServiceClient _lookUpsServiceClient;
        private readonly ILogger<UserClient> _logger;

        public LookupClient(LookUpsService.LookUpsServiceClient lookUpsServiceClient, ILogger<UserClient> logger)
        {

            _lookUpsServiceClient = lookUpsServiceClient;
            _logger = logger;
        }

        public async Task<Guid?> GetDefaultUser(DefaultUserType? orgType, TeamMemberType? teamMemberType)
        {
            try
            {
                if (orgType == null || teamMemberType == null)
                {
                    return null;
                }
                var defaultUser = await _lookUpsServiceClient.GetDefaultUserAsync(new RequestedGetDefaultUser()
                {
                    TeamMemberType = (int)teamMemberType,
                    OrgType = (int)orgType,
                   
                });

                if (defaultUser == null || string.IsNullOrWhiteSpace(defaultUser.UserId))
                {
                    _logger.LogWarning("GetDefaultUser returned null or empty UserId for OrgType: {OrgType}, TeamMemberType: {TeamMemberType}", orgType, teamMemberType);
                    return null;
                }

                if (Guid.TryParse(defaultUser.UserId, out var defaultUserId))
                {
                    return defaultUserId;
                }

                _logger.LogWarning("GetDefaultUser returned invalid GUID: {UserId}", defaultUser.UserId);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                return null;

            }
        }
      
    }

}
