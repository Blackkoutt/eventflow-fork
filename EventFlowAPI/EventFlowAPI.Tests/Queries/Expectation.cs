namespace EventFlowAPI.Tests.Queries
{
    public record Expectation(string Query, int Status, int[] Ids);
}
