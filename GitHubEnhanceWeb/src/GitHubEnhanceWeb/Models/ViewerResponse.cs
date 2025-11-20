using Newtonsoft.Json;

namespace GitHubEnhanceWeb.Models
{
    public class ViewerResponse
    {
        [JsonProperty("viewer")]
        public ViewerObject Viewer { get; set; } = null!;

        public class ViewerObject
        {
            [JsonProperty("login")]
            public string Login { get; set; } = "";
        }
    }
}