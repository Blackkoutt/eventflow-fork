namespace EventFlowAPI.Tests.Scenarios
{
    public record LookupCase(string Route, Dictionary<string, object> Create, Dictionary<string, object> Update, object Invalid, string UpdatedField);
}
