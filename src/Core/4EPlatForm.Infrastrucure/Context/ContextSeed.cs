using _4EPlatform.Domain.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace Infrastrucure.Context
{
    public class ContextSeed
    {
        private static AppDBContext _dbContext;
        private static IServiceProvider _serviceProvider;
        public static void Seed(AppDBContext appDbContext, IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _dbContext = appDbContext;
            _dbContext.Database.EnsureCreated();
            _serviceProvider = serviceProvider;

            SeedTaskType();
            bool isSeedData = configuration.GetSection("IsSeedData").Get<bool>();
            if (isSeedData)
            {

            }
        }

        private static void SeedTaskType()
        {
            try
            {

                string TaskTypeJson = File.ReadAllText(@"SeedData" + Path.DirectorySeparatorChar + "TaskType_SeedData.json");

                var TaskTypes = JsonConvert.DeserializeObject<List<TaskType>>(TaskTypeJson);

                if (TaskTypes != null && TaskTypes.Any())
                    if (TaskTypes != null && TaskTypes.Any())
                    {
                        _dbContext.Database.OpenConnection();
                        try
                        {
                            if (!_dbContext.TaskTypes.Any())
                            {
                                foreach (var TaskType in TaskTypes)
                                {
                                    TaskType.CreatedOn = DateTime.Now;
                                }

                                _dbContext.TaskTypes.AddRange(TaskTypes);
                                _dbContext.SaveChanges();
                            }
                            else
                            {
                                var existingTaskTypes = _dbContext.TaskTypes.ToList();
                                var newTaskTypes = TaskTypes
                                    .Where(na => !existingTaskTypes.Any(ea => ea.NameEn == na.NameEn))
                                    .ToList();

                                if (newTaskTypes.Any())
                                {
                                    foreach (var Agreement in newTaskTypes)
                                    {
                                        Agreement.CreatedOn = DateTime.Now;
                                    }

                                    _dbContext.TaskTypes.AddRange(newTaskTypes);
                                    _dbContext.SaveChanges();
                                }
                            }
                        }
                        finally
                        {
                            _dbContext.Database.CloseConnection();
                        }
                    }
            }
            catch
            {

            }

        }




    }
}
