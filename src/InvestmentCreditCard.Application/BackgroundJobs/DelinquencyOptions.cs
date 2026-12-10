namespace InvestmentCreditCard.Application.BackgroundJobs;

public sealed class DelinquencyOptions
{
    public const string SectionName = "Delinquency";

    public double ThresholdHours { get; set; } = 24;

    public string Cron { get; set; } = "0 * * * *";

    public TimeSpan Threshold
    {
        get
        {
            return TimeSpan.FromHours(ThresholdHours);
        }
    }
}
