using GitHubEnhanceWeb.Models;
using Microsoft.AspNetCore.Components;

namespace GitHubEnhanceWeb.Components.Shared.Rankings
{
    public partial class RankingTable : ComponentBase
    {
        [Parameter] public List<MemberRanking> Rankings { get; set; } = new();

        private string GetMemberDisplayName(OrgResponse.MemberNodeObject member)
        {
            return string.IsNullOrEmpty(member.Name) ? member.Login : $"{member.Name} ({member.Login})";
        }

        private string GetRankBadgeClass(int rank)
        {
            return rank switch
            {
                1 => "badge bg-warning text-dark",
                2 => "badge bg-secondary text-white",
                3 => "badge bg-success text-white",
                _ => "badge bg-primary text-white"
            };
        }

        private string GetRankIconClass(int rank)
        {
            return rank switch
            {
                1 => "bi bi-trophy-fill",
                2 => "bi bi-award-fill", 
                3 => "bi bi-star-fill",
                _ => ""
            };
        }

        private string GetRowClass(int rank)
        {
            return rank <= 3 ? "table-warning" : "";
        }

        private string GetAvatarInitials(string login)
        {
            return login.Substring(0, Math.Min(2, login.Length)).ToUpper();
        }

        private (double percentage, int maxScore) GetProgressData(MemberRanking ranking)
        {
            var maxScore = Rankings.FirstOrDefault()?.Score ?? 1;
            var percentage = maxScore > 0 ? (ranking.Score * 100.0 / maxScore) : 0;
            return (percentage, maxScore);
        }

        private string FormatNumber(int number)
        {
            return number.ToString("N0");
        }

        private string FormatPercentage(double percentage)
        {
            return percentage.ToString("F0");
        }
    }
}