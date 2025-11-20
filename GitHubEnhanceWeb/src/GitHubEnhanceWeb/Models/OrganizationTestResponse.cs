using Newtonsoft.Json;

namespace GitHubEnhanceWeb.Models
{
    public class OrganizationTestResponse
    {
        [JsonProperty("organization")]
        public OrganizationTestObject? Organization { get; set; }

        public class OrganizationTestObject
        {
            [JsonProperty("name")]
            public string Name { get; set; } = "";

            [JsonProperty("login")]
            public string Login { get; set; } = "";

            [JsonProperty("viewerCanAdminister")]
            public bool ViewerCanAdminister { get; set; }

            [JsonProperty("viewerIsAMember")]
            public bool ViewerIsAMember { get; set; }
        }
    }
}