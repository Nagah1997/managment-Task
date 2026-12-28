using _4EPlatForm.Infrastrucure.AI.Agents.Interfaces;

namespace _4EPlatform_API_Task.Controllers

{
    public class AgentController : ControllerBase
    {
        private readonly IAgentService _agentService;

        public AgentController(IAgentService agentService)
        {
            _agentService = agentService;
        }

        [HttpPost("ask ai agent for delay")]
        public async Task<IActionResult> Ask(string question)
        {
            var response = await _agentService.AskAsync(question);

            return Ok(response);
        }

    }
}
