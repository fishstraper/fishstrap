namespace FishstrapHelpers;

public static class ShortcutBuilder
{
    public static string BuildLaunchUri(long placeId, string? jobId = null) =>
        string.IsNullOrWhiteSpace(jobId)
            ? $"roblox://placeId={placeId}"
            : $"roblox://placeId={placeId}&gameInstanceId={jobId}";
}
