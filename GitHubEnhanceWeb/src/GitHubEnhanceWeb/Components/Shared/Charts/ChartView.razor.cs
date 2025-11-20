using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace GitHubEnhanceWeb.Components.Shared.Charts;

public partial class ChartView : ComponentBase
{
    [Inject] public IJSRuntime JSRuntime { get; set; } = default!;
    
    [Parameter] public object? ChartData { get; set; }
    [Parameter] public object? PieData { get; set; }
    [Parameter] public EventCallback OnRenderRequest { get; set; }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (ChartData != null && PieData != null)
        {
            await RenderChartsAsync();
        }
    }

    private async Task RenderChartsAsync()
    {
        try
        {
            await Task.Delay(500); // DOM—v‘f‚Ì€”õ‚ğ‘Ò‚Â
            await JSRuntime.InvokeVoidAsync("renderCharts", ChartData, PieData);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Chart rendering error: {ex.Message}");
        }
    }
}