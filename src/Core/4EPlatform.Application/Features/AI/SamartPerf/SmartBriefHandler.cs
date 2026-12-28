
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.AI.SamartPerf
{
    public class SmartBriefHandler(


_4EPlatForm.Infrastrucure.AI.AiTaskAssistant.IBCoreSmartClient smartClient
 ) : IRequestHandler<SmartBriefCommand, SmartBriefResponse>
    {
        public async Task<SmartBriefResponse> Handle(
            SmartBriefCommand command,
            CancellationToken cancellationToken)
        {
            var request = command.Request;

            var prompt = $"""
            You are an intelligent document analysis assistant.

            Analyze the following text and create a summary.

            Additional instructions:
            {request.AdditionalComment ?? "No additional instructions"}

            Output length:
            {request.OutputLength ?? "Medium"}

            Document:
            {request.Text}

            Important:
            - Do not invent information.
            - Mention important facts.
            - Highlight important dates and amounts.
            - Respond in Arabic.
            """;

            var result = await smartClient.GenerateResponseAsync(
                prompt,
                cancellationToken);

            return new SmartBriefResponse
            {
                Summary = result
            };
        }
    }
}
