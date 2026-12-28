using _4EPlatform.Application.Features.AI.OCR;
using _4EPlatform.Application.Features.AI.RAG.GenratetASKbyRag;
using _4EPlatform.Application.Features.AI.SamartPerf;
using _4EPlatForm.Infrastrucure.AI.AiTaskAssistant;

namespace _4EPlatform_API_Task.Controllers
{
    public class SmartAiController : BaseController

    {

        private readonly IMediator _mediator;

    public SmartAiController(IMediator mediator)
    {
        _mediator = mediator;
    }



        [HttpPost("briefText")]
        public async Task<IActionResult> GenerateBrief(
       [FromBody] SmartBriefRequest request,
       CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Text))
                return BadRequest("Text is required.");

            var result = await _mediator.Send(
                new SmartBriefCommand(request),
                cancellationToken);

            return Ok(result);
        }
        [HttpPost("extractText")]
        public async Task<IActionResult> GenerateOcr(
    [FromForm] SmartOcrRequest request,
    CancellationToken cancellationToken)
        {
           

            var result = await _mediator.Send(
                new SmartOcrCommand(request),
                cancellationToken);

            return Ok(result);
        }
        [HttpPost("generateTaskBYRAG")]
        public async Task<IActionResult> Generate(GenerateTaskCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                command, cancellationToken);

            return Ok(result);
        }
    }
}
