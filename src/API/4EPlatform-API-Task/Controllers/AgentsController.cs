using _4EPlatForm.Infrastrucure.AI.Agents.Interfaces;

namespace _4EPlatform_API_Task.Controllers

{
    public class AgentsController : ControllerBase
    {
        private readonly IAgentService _agentService;
        private readonly IManagmentAgentService _ManagmentAgentService;

        public AgentsController(IAgentService agentService, IManagmentAgentService ManagmentAgentService)
        {
            _agentService = agentService;
            _ManagmentAgentService= ManagmentAgentService;

        }

        [HttpPost("ask agent for delay,ended,statics tasks")]
        public async Task<IActionResult> Ask(string question)
        {
            var response = await _agentService.AskAsync(question);

            return Ok(response);
        }
        [HttpPost("ask about task")]
        public async Task<IActionResult> Asktask(string question)
        {
            var response = await _ManagmentAgentService.AskAsync(question);

            return Ok(response);
        }
        
    }
}
