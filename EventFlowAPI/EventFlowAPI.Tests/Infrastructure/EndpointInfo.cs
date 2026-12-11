namespace EventFlowAPI.Tests.Infrastructure
{
    public record EndpointInfo(string Method, string Route, string Access)
    {
        public string Describe()
        {
            return $"{Method} /{Route} => {Access}";
        }
    }
}
