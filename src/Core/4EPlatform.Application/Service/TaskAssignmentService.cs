using _4EPlatform.Application.Protos.TaskAssignmentProto;
using Microsoft.Extensions.Logging;

namespace _4EPlatform.Application.Service
{
    public class TaskAssignmentService(IUnitOfWork _unitOfWork, ILogger<TaskAssignmentService> _logger) : TaskAssignmentProtoService.TaskAssignmentProtoServiceBase
    {
        public override async Task<ResponseGetAllUserHaveTasks> GetAllUserHaveTasks(RequesteGetAllUserHaveTasks request, ServerCallContext context)
        {
            try
            {

                var taskAssignmentDTOProtos = await _unitOfWork.Repository<TaskAssignment>()
                      .GetAllAsTracking(a => a.UserId != null && a.UserId != Guid.Empty)
                      .GroupBy(a => a.UserId)
                      .Select(a => new TaskAssignmentDTOProto
                      {
                          UserId = a.Key.ToString(),
                          CreatedOn = a.Select(b => b.CreatedOn).Max().ToString()
                      })
                      .ToListAsync();

                return new ResponseGetAllUserHaveTasks
                {
                    TaskAssignmentDTOProto = { taskAssignmentDTOProtos }
                };
            }
            catch (Exception ex)
            {


                _logger.LogError(ex, "An unexpected error occurred in GetAllUserHaveTasks");
                throw new RpcException(new Status(StatusCode.Internal, "An internal error occurred while processing your request."));
            }

        }
        public override async Task<ResponseGetTasksWorkload> GetTasksWorkload(RequesteGetTasksWorkload request, ServerCallContext context)
        {

            try
            {
                // تحويل الـ IDs مع تجاهل القيم غير الصحيحة
                var userIds = request.UserIds
                    .Select(a => Guid.TryParse(a, out Guid us) ? us : Guid.Empty)
                    .Where(a => a != Guid.Empty)
                    .ToList();

                // تحويل آمن للتاريخ
                DateTime? startDate = DateTime.TryParse(request.StartDate, out var sd) ? sd : null;
                DateTime? endDate = DateTime.TryParse(request.EndDate, out var ed) ? ed : null;

                var query = _unitOfWork.Repository<TaskAssignment>()
                    .GetAllAsNoTracking(a => a.UserId != null && userIds.Contains(a.UserId.Value));

                var groupedMembers = await query
                    .GroupBy(te => te.UserId)
                    .Select(g => new TasksWorkloadDTOProto
                    {
                        UserId = g.Key.Value.ToString(),

                        CurrentWorkload = g.Sum(s => s.Task.Status != taskStatus.Archived
                                                    ? s.Task.Weight
                                                    : 0) ?? 0,

                        CountCurrentTasks = g.Count(s => s.Task.Status != taskStatus.Archived),

                        TotalWorkload = g.Sum(s =>
                                                   (!startDate.HasValue || s.Task.CreatedOn >= startDate) &&
                                                   (!endDate.HasValue || s.Task.CreatedOn <= endDate)
                                                   ? s.Task.Weight
                                                   : 0) ?? 0
                    })
                    .ToListAsync();



                return new ResponseGetTasksWorkload
                {
                    TaskAssignmentDTOProto = { groupedMembers }
                };
            }
            catch (Exception ex)
            {


                _logger.LogError(ex, "An unexpected error occurred in GetTasksWorkload");
                throw new RpcException(new Status(StatusCode.Internal, "An internal error occurred while processing your request."));
            }


        }
        public override async Task<TaskGlobalSummaryResponseProto> GetGlobalStats(RequesteGetTasksWorkload request, ServerCallContext context)
        {
            // تحويل آمن للتاريخ
            DateTime? startDate = DateTime.TryParse(request.StartDate, out var sd) ? sd : null;
            DateTime? endDate = DateTime.TryParse(request.EndDate, out var ed) ? ed : null;

            // تحويل الـ IDs مع تجاهل القيم غير الصحيحة
            var allMatchedUserIds = request.UserIds
                .Select(a => Guid.TryParse(a, out Guid us) ? us : Guid.Empty)
                .Where(a => a != Guid.Empty)
                .ToList();

            if (!allMatchedUserIds.Any())
            {
                return new TaskGlobalSummaryResponseProto
                {
                    TotalCurrent = 0,
                    TotalOverall = 0,
                    TotalTasks = 0
                };
            }

            var taskStats = await _unitOfWork.Repository<TaskAssignment>()
                .GetAllAsTracking(a => a.UserId.HasValue && allMatchedUserIds.Contains(a.UserId.Value))
                .Select(s => new
                {
                    IsCurrent = s.Task.Status != taskStatus.Archived,
                    CurrentVal = s.Task.Status != taskStatus.Archived ? (s.Task.Weight) : 0,
                    TotalVal = (!startDate.HasValue || s.Task.CreatedOn >= startDate) &&
                               (!endDate.HasValue || s.Task.CreatedOn <= endDate)
                               ? (s.Task.Weight) : 0
                })
                .GroupBy(x => 1)
                .Select(g => new TaskGlobalSummaryResponseProto
                {
                    TotalCurrent = g.Sum(x => x.CurrentVal) ?? 0,
                    TotalOverall = g.Sum(x => x.TotalVal) ?? 0,
                    TotalTasks = g.Count(x => x.IsCurrent)
                })
                .FirstOrDefaultAsync();

            return taskStats ?? new TaskGlobalSummaryResponseProto();
        }
    }
}
