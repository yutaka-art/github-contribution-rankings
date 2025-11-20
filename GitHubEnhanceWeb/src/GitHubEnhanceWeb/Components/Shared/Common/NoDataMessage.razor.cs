using Microsoft.AspNetCore.Components;

namespace GitHubEnhanceWeb.Components.Shared.Common;

public partial class NoDataMessage : ComponentBase
{
    [Parameter] public bool NoDataAvailable { get; set; }
}