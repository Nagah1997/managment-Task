using _4EPlatform.Application.Protos.TransactionTaskProto;

namespace _4EPlatform.Application.Service
{
    public class TaskService(IUnitOfWork _unitOfWork) : TransactionTaskProtoService.TransactionTaskProtoServiceBase
    {

        public override async Task<GetTransactionTaskByIdResponse> GetTransactionTaskById(GetTransactionTaskByIdRequest request, ServerCallContext context)
        {
            var id = Guid.TryParse(request.TaskId, out var Id) ? Id : Guid.Empty;

            var entity = _unitOfWork.Repository<Domain.Models.Task>()
    .GetAllAsTracking(x => x.Id == id).Include(x=>x.Assignments)
    .FirstOrDefault();

            if (entity == null)
                return null;

            var task = new TransactionTaskProtoModel
            {
                Id = entity.Id.ToString(),
                NameAr = entity.NameAr
              ,
                Description = entity.Description,
                IsInvocation = entity.IsInvocation,
                TaskNumber = entity.TaskNumber,
                DueDate = entity.DueDate.ToString(),
                TaskTypeId = entity.TaskTypeId.ToString(),
                TaskTypeNameAr = entity.TaskType?.NameAr ?? "",
                TaskTypeNameEn = entity.TaskType?.NameEn ?? "",
                Time = entity.Time.ToString(),
                Weight = entity.Weight ?? 0,
                TransactionId = entity.TransactionId.ToString()
            };

            task.Assignments.AddRange(
                entity.Assignments.Select(ass => new TaskAssignmentsProto
                {
                    UserId = ass.UserId.ToString(),
                    Status = (int)ass.Status
                })
            );

            task.Attachments.AddRange(
                entity.Attachments
                    .Where(a => a.taskAttachmentType == TaskAttachmentType.Transaction)
                    .Select(at => new TaskAttachmentProto
                    {
                        FileName = at.FileName,
                        FileUrl = at.FileUrl,
                        Description = at.Description,
                        LkAttachmentTypeId = at.LkAttachmentTypeId.ToString(),
                        LkSecretLevelId = at.LkSecretLevelId.ToString(),
                        Name = at.Name,
                        Note = at.Note,
                        IsAttachmentMain = at.IsAttachmentMain,
                        UrlType = (int)at.UrlType
                    })
            );

            task.TaskOrgType.AddRange(
          entity.TaskOrgs?.Select(o => (int)o.taskOrgType)
          ?? Enumerable.Empty<int>());

            var response = new GetTransactionTaskByIdResponse();
            response.TransactionTaskProtoModel = task;
            return response;
        }
    }
}
