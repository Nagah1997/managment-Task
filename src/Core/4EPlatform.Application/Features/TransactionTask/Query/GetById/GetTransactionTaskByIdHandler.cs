using _4EPlatform.Application.LookupsProto.Protos;

namespace _4EPlatform.Application.Features.TransactionTask.Query.GetById
{
    public class GetTransactionTaskByIdHandler : IRequestHandler<GetTranscationTaskByIdQuery, Result<TransactionTaskDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Guid _loggedInUser;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly UserProtoService.UserProtoServiceClient _userProto;
        private readonly UserProtoHelper _userHelper;
        private readonly LookUpsService.LookUpsServiceClient _lookupclient;
        public GetTransactionTaskByIdHandler(IUnitOfWork unitOfWork, IHttpContextAccessor _httpContextAccessor, IStringLocalizer<SharedResource> sharedLocalizer, UserProtoService.UserProtoServiceClient userProto, UserProtoHelper userHelper, LookUpsService.LookUpsServiceClient lookupclient)
        {
            _unitOfWork = unitOfWork;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor); ;
            _sharedLocalizer = sharedLocalizer;
            _userProto = userProto;
            _userHelper = userHelper;
            _lookupclient = lookupclient;
        }

        /// <summary>
        /// Handles retrieving transaction task details by task or transaction identifier.
        /// Extracts task information, attachments, and assignments, enriching them with user and lookup details.
        /// </summary>
        public async Task<Result<TransactionTaskDto>> Handle(GetTranscationTaskByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<Domain.Models.Task>()
               .GetAllAsTracking(x =>
                   x.Id == request.Id
                   || x.TransactionId == request.Id
                   || x.TaskTransactions.Any(tt => tt.TransactionId == request.Id)
               )
               .OrderByDescending(x => x.CreatedOn)
               .Select(x => new TransactionTaskDto()
               {
                   Id = x.Id,
                   TransactionId = request.Id,
                   TaskNumber = x.TaskNumber,
                   NameAr = x.NameAr,

                   Description = x.Description,
                   DueDate = x.DueDate,
                   Time = x.Time,
                   ReceivedDate = x.CreatedOn,
                   Status = x.Status,
                   Weight = x.Weight,
                   CreatedBy = x.CreatedBy,
                   TaskTypeId = x.TaskTypeId,
                   IsInvocation = x.IsInvocation,
                   AttachmentDtos = x.Attachments.Where(at => at.State != State.Deleted).Select(at => new TaskAttachmentDto()
                   {
                       Id = at.Id,
                       FileName = at.FileName,
                       FileUrl = at.FileUrl,
                       Description = at.Description,
                       Name = at.Name,
                       Note = at.Note,
                       LkSecretLevelId = at.LkSecretLevelId,
                       LkAttachmentTypeId = at.LkAttachmentTypeId,
                       IsAttachmentMain = at.IsAttachmentMain,
                       UrlType = at.UrlType,
                       taskAttachmentType = at.taskAttachmentType,
                   }).ToList() ?? new List<TaskAttachmentDto>(),
                   TaskOrgsDtos = x.TaskOrgs.Where(at => at.State != State.Deleted).Select(at => new TaskOrgsDto()
                   {
                       Id = at.Id,
                       TaskId = at.TaskId,
                       taskOrgType = at.taskOrgType,
                   }).ToList() ?? new List<TaskOrgsDto>(),
                   AssignmentDtos = x.Assignments
                                        .Where(ass => ass.Status == AssignmentStatus.InProgress)
                                        .Select(ass => new TaskAssignmentDto()
                   {
                       Id = ass.Id,
                       UserId = ass.UserId,
                       Status = ass.Status,

                   }).ToList() ?? new List<TaskAssignmentDto>(),
               }).FirstOrDefault() ?? new TransactionTaskDto();


            PopulateUsersData(entity);
            PopulateLookupData(entity);



            return Result<TransactionTaskDto>.Success(entity, _sharedLocalizer["RetrievedSuccessfully"]);

        }


        public ResponseLookUpSecertLevelList GetLookupSafe(RequestedLookUpList ids)
        {
            try
            {
                var response = _lookupclient.GetListOfSecretLevel(ids);

                if (response == null || response.LookUpData == null)
                    return new ResponseLookUpSecertLevelList();

                return response;
            }
            catch
            {
                return new ResponseLookUpSecertLevelList(); // return empty list
            }
        }

        private void PopulateUsersData(TransactionTaskDto? entity)
        {
            var userIds = new RequestedUserList();
            userIds.UserId.Add(entity?.CreatedBy.ToString());
            userIds.UserId.AddRange(
                entity?.AssignmentDtos?
                    .Select(x => x.UserId.ToString())
                    .ToList()
            );

            var allUserData = _userHelper.GetUsersSafe(userIds);
            if (entity != null)
            {
                entity.CreatedByImage = allUserData.UserData
                    .Where(us => us.UserId.Equals(entity?.CreatedBy.ToString(), StringComparison.OrdinalIgnoreCase))
                    .Select(x => x.ImgUrl)
                    .FirstOrDefault() ?? "";

                entity.CreatedByName = allUserData.UserData
                    .Where(us => us.UserId.Equals(entity?.CreatedBy.ToString(), StringComparison.OrdinalIgnoreCase))
                    .Select(x => $"{x.FirstName} {x.SecondName} {x.ThirdName} {x.FourthName}")
                    .FirstOrDefault();

                foreach (var user in entity?.AssignmentDtos ?? new List<TaskAssignmentDto>())
                {
                    user.UserIamge = allUserData.UserData
                        .Where(us => us.UserId.Equals(user.UserId.ToString(), StringComparison.OrdinalIgnoreCase))
                        .Select(x => x.ImgUrl)
                        .FirstOrDefault();

                    user.FullName = allUserData.UserData
                        .Where(us => us.UserId.Equals(user.UserId.ToString(), StringComparison.OrdinalIgnoreCase))
                        .Select(x => $"{x.FirstName} {x.SecondName} {x.ThirdName} {x.FourthName}")
                        .FirstOrDefault();
                }
            }
        }

        private void PopulateLookupData(TransactionTaskDto? entity)
        {
            var lookupIds = new RequestedLookUpList();
            lookupIds.LookUpId.AddRange(
                entity?.AttachmentDtos?
                    .Select(x => x.LkSecretLevelId.ToString())
            );

            var lookups = GetLookupSafe(lookupIds);

            foreach (var attachment in entity?.AttachmentDtos ?? new List<TaskAttachmentDto>())
            {
                var lookup = lookups.LookUpData
                    .FirstOrDefault(us => us.Id.Equals(attachment.LkSecretLevelId.ToString(), StringComparison.OrdinalIgnoreCase));

                attachment.LkSecretLevelNameAr = lookup?.NameAr ?? "";
                attachment.LkSecretLevelNameEn = lookup?.NameEn ?? "";
            }
        }


    }

}


