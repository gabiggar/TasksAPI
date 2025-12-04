using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using Tasks.Communication.Responses;

namespace Tasks.Application.UseCases.Task.GetAll
{
    public class GetAllTaskUseCase
    {
        public ResponseAllTaskJson Execute()
        {
            return new ResponseAllTaskJson
            {
                Tasks = new List<ResponseRegisterTaskJson>
                {
                    new ResponseRegisterTaskJson
                    {
                        Id = Guid.NewGuid(),
                        Name = "Task 1",
                        Description = "Description for Task 1",
                        DueDate = DateTime.Now.AddDays(5),
                        Priority = "high",
                        Status = "open"
                    },
                    new ResponseRegisterTaskJson
                    {
                        Id = Guid.NewGuid(),
                        Name = "Task 2",
                        Description = "Description for Task 2",
                        DueDate = DateTime.Now.AddDays(10),
                        Priority = "medium",
                        Status = "in progress"
                    }
                }
            };
        }

    }
}
