using GitHubEnhanceWeb.Models;

namespace GitHubEnhanceWeb.Components.Shared.Rankings
{
    public class MemberRanking
    {
        public int Rank { get; set; }
        public OrgResponse.MemberNodeObject Member { get; set; } = null!;
        public int Score { get; set; }
    }
}