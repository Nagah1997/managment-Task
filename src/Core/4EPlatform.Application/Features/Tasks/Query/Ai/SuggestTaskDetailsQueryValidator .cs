using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.Tasks.Query.Ai
{
    public class SuggestTaskDetailsQueryValidator : AbstractValidator<SuggestTaskDetailsQuery>
    {
        public SuggestTaskDetailsQueryValidator()
        {
            RuleFor(x => x.RoughIdea).NotEmpty().MaximumLength(1000);
        }
    }
}
