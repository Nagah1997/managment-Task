namespace _4EPlatform.Application.IClientGrpc.Lookup
{
    public interface ILookupClient
    {
        public Task<Guid?> GetDefaultUser(DefaultUserType? orgType, TeamMemberType? teamMemberType);
       
    }
}
