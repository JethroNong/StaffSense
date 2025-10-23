public sealed record DashboardPulse(
    double AutoApprovalRate,
    int PendingEscalations,
    double ReadinessScore,
    IReadOnlyCollection<KpiTrendPoint> AutoApprovalTrend,
    IReadOnlyCollection<KpiTrendPoint> EscalationTrend
);

public sealed record KpiTrendPoint(DateTime TimestampUtc, double Value);
