public record TaskGuideline(
    string Role,
    string Title,
    string Content
);

public static class TaskGuidelines
{
    public static List<TaskGuideline> GetAll()
    {
        return new()
        {
            new(
                "Developer",
                "Developer Task Guidelines",
                """
                Developer tasks must include:

                1. Clear technical problem.
                2. Root cause investigation.
                3. Proposed technical solution.
                4. Acceptance criteria.
                5. Mention affected APIs or components.

                Use clear technical language.
                Start the title with an action verb.
                """
            ),

            new(
                "Tester",
                "Tester Task Guidelines",
                """
                Tester tasks must include:

                1. Test scenario.
                2. Preconditions.
                3. Expected result.
                4. Actual result if applicable.
                5. Edge cases.
                6. Regression testing requirements.

                The description should explain
                how the functionality will be tested.
                """
            ),

            new(
                "Team Leader",
                "Team Leader Task Guidelines",
                """
                Team Leader tasks must include:

                1. Business objective.
                2. Expected business impact.
                3. Required team actions.
                4. Dependencies.
                5. Delivery expectations.

                The description should be clear
                and understandable to the team.
                """
            )
        };
    }
}