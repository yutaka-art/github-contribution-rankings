using GitHubEnhanceWeb.Models;
using Microsoft.AspNetCore.Components;

namespace GitHubEnhanceWeb.Components.Shared.Statistics;

public partial class StatisticsCards : ComponentBase
{
    [Parameter] public ContributionStats Stats { get; set; } = new();
}