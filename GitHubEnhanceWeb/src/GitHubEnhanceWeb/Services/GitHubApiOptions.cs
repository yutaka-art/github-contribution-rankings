namespace GitHubEnhanceWeb.Services
{
    public class GitHubApiOptions
    {
        public const string SectionName = "GitHubApi";
        
        public int MaxRetries { get; set; } = 3;
        public int MaxPages { get; set; } = 100; // 20‚©‚ç100‚É‘‰Ái5000Œ‚Ü‚Åæ“¾‰Â”\j
        public int RetryDelayMs { get; set; } = 1000;
    }
}