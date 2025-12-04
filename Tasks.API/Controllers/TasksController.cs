using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tasks.Application.UseCases.Task.Delete;
using Tasks.Application.UseCases.Task.GetAll;
using Tasks.Application.UseCases.Task.GetById;
using Tasks.Application.UseCases.Task.Register;
using Tasks.Application.UseCases.Task.Update;
using Tasks.Communication.Requests;
using Tasks.Communication.Responses;

namespace Tasks.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly RegisterTaskUseCase _registerTaskUseCase;
        private readonly GetAllTaskUseCase _getAllTaskUseCase;
        private readonly GetTaskByIdUseCase _getTaskByIdUseCase;
        private readonly UpdateTaskUseCase _updateTaskUseCase;
        private readonly DeleteTaskUseCase _deleteTaskUseCase;

        public TasksController
            (
            RegisterTaskUseCase registerTaskUseCase, 
            GetAllTaskUseCase getAllTaskUseCase, 
            GetTaskByIdUseCase getTaskByIdUseCase,
            UpdateTaskUseCase updateTaskUseCase,
            DeleteTaskUseCase deleteTaskUseCase
            )
        {
            _registerTaskUseCase = registerTaskUseCase;
            _getAllTaskUseCase = getAllTaskUseCase;
            _getTaskByIdUseCase = getTaskByIdUseCase;
            _updateTaskUseCase = updateTaskUseCase;
            _deleteTaskUseCase = deleteTaskUseCase;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ResponseRegisterTaskJson),StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ResponseErrorJson),StatusCodes.Status400BadRequest)]
        public IActionResult Register([FromBody] RequestTaskJson request)
        {
            var response = _registerTaskUseCase.Execute(request);

            return Created(string.Empty, response);
        }

        [HttpGet]
        [ProducesResponseType(typeof(ResponseAllTaskJson),StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult GetAll()
        {
            var response = _getAllTaskUseCase.Execute();

            if (response.Tasks == null || !response.Tasks.Any())
            {
                return NoContent();
            }

            return Ok(response);
            
        }

        [HttpGet]
        [Route("{id}")]
        [ProducesResponseType(typeof(ResponseRegisterTaskJson),StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
        public IActionResult GetById(Guid id)
        {
            var response = _getTaskByIdUseCase.Execute(id);

            return Ok(response);
        }

        [HttpPut]
        [Route("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
        public IActionResult Update([FromRoute] Guid id, [FromBody] RequestTaskJson request)
        {
            var useCase = _updateTaskUseCase;
            useCase.Execute(id, request);

            return NoContent();
        }

        [HttpDelete]
        [Route("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
        public IActionResult Delete(Guid id)
        {
            var useCase = _deleteTaskUseCase;
            useCase.Execute(id);

            return NoContent();
        }
    }
}
