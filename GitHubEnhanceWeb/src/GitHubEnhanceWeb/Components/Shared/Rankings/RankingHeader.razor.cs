using Microsoft.AspNetCore.Components;

namespace GitHubEnhanceWeb.Components.Shared.Rankings
{
    public partial class RankingHeader : ComponentBase
    {
        [Parameter] public string RankingTitle { get; set; } = "";
        [Parameter] public string SelectedRankingType { get; set; } = "total";
        [Parameter] public string SelectedViewType { get; set; } = "table";
        [Parameter] public int DisplayCount { get; set; } = 10;
        [Parameter] public EventCallback<string> OnRankingTypeChange { get; set; }
        [Parameter] public EventCallback OnTableViewSelected { get; set; }
        [Parameter] public EventCallback OnChartViewSelected { get; set; }

        private async Task OnRankingTypeChanged(ChangeEventArgs e)
        {
            var value = e.Value?.ToString() ?? "total";
            await OnRankingTypeChange.InvokeAsync(value);
        }

        private async Task OnTableViewClick()
        {
            await OnTableViewSelected.InvokeAsync();
        }

        private async Task OnChartViewClick()
        {
            await OnChartViewSelected.InvokeAsync();
        }

        private string GetViewButtonClass(string viewType)
        {
            return SelectedViewType == viewType ? "btn-primary" : "btn-outline-primary";
        }

        private string GetRankingDescription()
        {
            var contributorType = SelectedRankingType switch
            {
                "total" => "total contributors",
                "commits" => "commit contributors",
                "prs" => "pull request contributors",
                "reviews" => "review contributors",
                _ => "contributors"
            };

            return $"Top {DisplayCount} {contributorType}";
        }
    }
}