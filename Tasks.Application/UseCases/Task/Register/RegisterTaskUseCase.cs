using Tasks.Communication.Requests;
using Tasks.Communication.Responses;

namespace Tasks.Application.UseCases.Task.Register
{
    public class RegisterTaskUseCase
    {
        public ResponseRegisterTaskJson Execute(RequestTaskJson request)
        {
            return new ResponseRegisterTaskJson
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                DueDate = request.DueDate,
                Priority = request.Priority,
                Status = request.Status
            };
        }
    }
}
