using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tasks.Communication.Responses;

namespace Tasks.Application.UseCases.Task.GetById
{
    public class GetTaskByIdUseCase
    {
        public ResponseTaskJson Execute(Guid id)
        {
            return new ResponseTaskJson
            {
                Id = id,
                Name = "Task Example",
                Description = "This is an example task retrieved by ID.",
                DueDate = DateTime.Now.AddDays(7),
                Priority = "medium",
                Status = "in progress"
            };
        }
    }
}
