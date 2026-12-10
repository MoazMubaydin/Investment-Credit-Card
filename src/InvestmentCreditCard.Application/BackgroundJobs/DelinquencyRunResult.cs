namespace InvestmentCreditCard.Application.BackgroundJobs;

public sealed record DelinquencyRunResult(int CandidateCount, int MarkedDelinquentCount, int FailedCount);
