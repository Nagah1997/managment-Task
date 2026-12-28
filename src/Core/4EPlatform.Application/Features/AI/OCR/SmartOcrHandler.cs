using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.AI.OCR
{
    using _4EPlatForm.Infrastrucure.AI.AiTaskAssistant;
    using MediatR;

    public class SmartOcrHandler(
        IBCoreSmartClient smartClient
    ) : IRequestHandler<SmartOcrCommand, SmartOcrResponse>
    {
        public async Task<SmartOcrResponse> Handle(
            SmartOcrCommand command,
            CancellationToken cancellationToken)
        {
            var file = command.Request.File;

            if (file == null || file.Length == 0)
                throw new ArgumentException("File is required.");

            var extractedText = await smartClient.ExtractTextAsync(
                file,
                cancellationToken);

            return new SmartOcrResponse
            {
                ExtractedText = extractedText
            };
        }
    }
}
