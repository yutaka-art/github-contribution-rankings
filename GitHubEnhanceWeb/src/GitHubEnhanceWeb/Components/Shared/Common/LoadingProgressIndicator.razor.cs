using Microsoft.AspNetCore.Components;
using GitHubEnhanceWeb.Models;

namespace GitHubEnhanceWeb.Components.Shared.Common
{
    public partial class LoadingProgressIndicator : ComponentBase
    {
        [Parameter] public LoadingProgress? Progress { get; set; }

        protected string GetOverallProgressPercentage()
        {
            return Progress?.OverallProgressPercentage.ToString("F0") ?? "0";
        }

        protected string GetCurrentStepProgressPercentage()
        {
            return Progress?.CurrentStepProgressPercentage.ToString("F0") ?? "0";
        }

        protected string GetOverallProgressWidth()
        {
            return $"{Progress?.OverallProgressPercentage ?? 0}%";
        }

        protected string GetCurrentStepProgressWidth()
        {
            return $"{Progress?.CurrentStepProgressPercentage ?? 0}%";
        }

        protected bool HasDetailedProgress()
        {
            return Progress?.TotalItems > 0;
        }

        protected bool HasError()
        {
            return !string.IsNullOrEmpty(Progress?.ErrorMessage);
        }

        protected string GetProgressText()
        {
            if (Progress == null)
                return "0 of 0 completed";
            
            return $"{Progress.ProcessedItems} of {Progress.TotalItems} completed";
        }

        protected string GetStepText()
        {
            if (Progress == null)
                return "Step 0 of 0";
            
            return $"Step {Progress.CurrentStep} of {Progress.TotalSteps}";
        }

        protected string GetCurrentStepDescription()
        {
            return Progress?.CurrentStepDescription ?? "Preparing...";
        }

        protected string GetErrorMessage()
        {
            return Progress?.ErrorMessage ?? string.Empty;
        }

        protected string GetCurrentStepProgressBadge()
        {
            return HasDetailedProgress() ? $"{GetCurrentStepProgressPercentage()}%" : string.Empty;
        }
    }
}