public class UserProtoHelper
{
    private readonly UserProtoService.UserProtoServiceClient _userProto;

    public UserProtoHelper(UserProtoService.UserProtoServiceClient userProto)
    {
        _userProto = userProto;
    }

    /// <summary>
    /// Call Proto safely and always return ResponseUserDataList (empty if failed)
    /// </summary>
    public ResponseUserDataList GetUsersSafe(RequestedUserList userIds)
    {
        try
        {
            var response = _userProto.GetListOfUsers(userIds);

            if (response == null || response.UserData == null)
                return new ResponseUserDataList();

            return response;
        }
        catch
        {
            return new ResponseUserDataList(); // return empty list
        }
    }

}
