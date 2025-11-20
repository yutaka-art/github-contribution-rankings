namespace GitHubEnhanceWeb.Models
{
    public class LoadingProgress
    {
        public int CurrentStep { get; set; }
        public int TotalSteps { get; set; }
        public string CurrentStepDescription { get; set; } = string.Empty;
        public int ProcessedItems { get; set; }
        public int TotalItems { get; set; }
        public double OverallProgressPercentage => TotalSteps > 0 ? (double)CurrentStep / TotalSteps * 100 : 0;
        public double CurrentStepProgressPercentage => TotalItems > 0 ? (double)ProcessedItems / TotalItems * 100 : 0;
        public bool IsCompleted { get; set; }
        public string? ErrorMessage { get; set; }

        public LoadingProgress()
        {
            CurrentStep = 0;
            TotalSteps = 4; // API connection test, organization access test, basic member info fetch, contribution info fetch
            CurrentStepDescription = "Preparing...";
            ProcessedItems = 0;
            TotalItems = 0;
            IsCompleted = false;
        }

        public void UpdateStep(int step, string description, int totalItems = 0)
        {
            CurrentStep = step;
            CurrentStepDescription = description;
            ProcessedItems = 0;
            TotalItems = totalItems;
        }

        public void UpdateProgress(int processedItems)
        {
            ProcessedItems = processedItems;
        }

        public void Complete()
        {
            CurrentStep = TotalSteps;
            CurrentStepDescription = "Completed";
            ProcessedItems = TotalItems;
            IsCompleted = true;
        }

        public void SetError(string errorMessage)
        {
            ErrorMessage = errorMessage;
            IsCompleted = true;
        }
    }
}