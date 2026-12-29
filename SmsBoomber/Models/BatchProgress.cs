namespace SmsBoomber.Models;

public sealed record BatchProgress(int CompletedCount, int SucceededCount, int TotalCount);
