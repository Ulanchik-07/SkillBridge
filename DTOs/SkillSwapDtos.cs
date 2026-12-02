using SkillBridge.Models;

namespace SkillBridge.DTOs;

public sealed record SkillMatchDto(
    int TotalScore,
    int FirstDirectionScore,
    int SecondDirectionScore,
    IReadOnlyList<string> MatchedSkillNames);

public sealed record SkillSwapUserDto(
    string Id,
    string Initials,
    string DisplayName,
    string? City,
    string? University,
    string? Specialty,
    string? Description,
    IReadOnlyList<UserSkillDto> TeachingSkills,
    IReadOnlyList<UserSkillDto> WantedSkills,
    SkillMatchDto Match);

public sealed class CreateSkillExchangeRequestDto
{
    public string ReceiverId { get; set; } = "";
    public int OfferedSkillId { get; set; }
    public int RequestedSkillId { get; set; }
    public ExchangeFormat Format { get; set; } = ExchangeFormat.Online;
    public string? PreferredTime { get; set; }
    public string? Message { get; set; }
}

public sealed record SkillExchangeRequestDto(
    int Id,
    string SenderId,
    string SenderName,
    string ReceiverId,
    string ReceiverName,
    int OfferedSkillId,
    string OfferedSkillName,
    int RequestedSkillId,
    string RequestedSkillName,
    RequestStatus Status,
    ExchangeFormat Format,
    string? PreferredTime,
    string? Message,
    DateTime CreatedAtUtc);

public sealed class SkillSwapFilterDto
{
    public string? Search { get; set; }
    public string? Category { get; set; }
    public string? City { get; set; }
    public string? University { get; set; }
    public SkillLevel? Level { get; set; }
    public int MinimumMatch { get; set; }
    public string SortBy { get; set; } = "match";
}

public sealed record SkillSwapStatisticsDto(
    int AvailablePartners,
    int IncomingPending,
    int ActiveExchanges,
    int CompletedExchanges);
