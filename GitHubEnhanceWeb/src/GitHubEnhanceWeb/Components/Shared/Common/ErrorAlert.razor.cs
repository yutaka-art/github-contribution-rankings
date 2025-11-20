using Microsoft.AspNetCore.Components;

namespace GitHubEnhanceWeb.Components.Shared.Common;

public partial class ErrorAlert : ComponentBase
{
    [Parameter] public string? ErrorMessage { get; set; }
}