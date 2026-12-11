using System.Text.Json.Serialization;

namespace PersianCat.Resume.Models;

// مدل‌های داده‌ی رزومه که از wwwroot/data/resume.json خوانده می‌شوند.
// فیلدهای متنی «کلید بومی‌سازی» هستند و متن واقعی از Resources/{culture}.json می‌آید؛
// پس ساختار داده یک بار تعریف می‌شود و برای هر سه زبان مشترک است.

public sealed record ResumeData
{
    public required Profile Profile { get; init; }
    public IReadOnlyList<Specialization> Specializations { get; init; } = [];
    public required SkillSet Skills { get; init; }
    public IReadOnlyList<ExperienceItem> Experience { get; init; } = [];
    public required Roadmap Roadmap { get; init; }

    public IReadOnlyList<Stat> Stats =>
    [
        new(Specializations.Count, "StatAreasLabel"),
        new(Skills.Technologies.Count, "StatTechLabel"),
        new(Roadmap.Tracks.Sum(t => t.Domains.Sum(d => d.Items.Count)), "StatRoadmapLabel")
    ];
}

public sealed record Profile
{
    public DateOnly BirthDate { get; init; }
    public string Email { get; init; } = string.Empty;
    public string Avatar { get; init; } = string.Empty;
    public string Logo { get; init; } = string.Empty;
    public IReadOnlyList<SocialLink> Social { get; init; } = [];
}

/// <summary>لینک شبکه‌ی اجتماعی. Label نام برند است و ترجمه نمی‌شود.</summary>
public sealed record SocialLink(string Label, string Url, string Icon);

/// <summary>عدد خلاصه برای کارت About؛ از خود داده محاسبه می‌شود تا هیچ‌وقت کهنه نشود.</summary>
public sealed record Stat(int Value, string Label);

public sealed record Specialization(string Icon, string Title, string Description);

public sealed record SkillSet
{
    public IReadOnlyList<SkillLevel> Bars { get; init; } = [];

    /// <summary>نام تکنولوژی‌ها؛ نام خاص هستند و ترجمه نمی‌شوند.</summary>
    public IReadOnlyList<string> Technologies { get; init; } = [];
}

public sealed record SkillLevel(string Label, int Value);

[JsonConverter(typeof(JsonStringEnumConverter<ExperienceKind>))]
public enum ExperienceKind
{
    Work,
    Education
}

public sealed record ExperienceItem
{
    public ExperienceKind Kind { get; init; }
    public string Label { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Subtitle { get; init; } = string.Empty;

    /// <summary>نام شرکت (نام خاص، اختیاری). خالی یعنی نمایش داده نشود.</summary>
    public string Company { get; init; } = string.Empty;

    /// <summary>بازه‌ی زمانی، مثل «2019 – 2024» (اختیاری).</summary>
    public string Period { get; init; } = string.Empty;

    public IReadOnlyList<string> Points { get; init; } = [];
    public IReadOnlyList<string> Technologies { get; init; } = [];
}

[JsonConverter(typeof(JsonStringEnumConverter<Priority>))]
public enum Priority
{
    Must,
    Good,
    Optional
}

public sealed record Roadmap
{
    public IReadOnlyList<RoadmapTrack> Tracks { get; init; } = [];
    public IReadOnlyList<RoadmapMilestone> Timeline { get; init; } = [];
}

public sealed record RoadmapTrack
{
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public IReadOnlyList<RoadmapDomain> Domains { get; init; } = [];
}

public sealed record RoadmapDomain
{
    public string Title { get; init; } = string.Empty;
    public Priority Priority { get; init; }
    public IReadOnlyList<RoadmapItem> Items { get; init; } = [];
}

public sealed record RoadmapItem
{
    public string Title { get; init; } = string.Empty;
    public string Details { get; init; } = string.Empty;
    public string? Level { get; init; }
    public Priority Priority { get; init; }
}

public sealed record RoadmapMilestone(string Title, string Details);
