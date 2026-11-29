using System.Globalization;
using System.Text;

namespace Module.Status;

/// <summary>Draws a <see cref="StatusView"/> as plain text. No colour codes, so a snapshot test can pin the output.</summary>
public static class StatusText
{
    /// <param name="v">The view to draw.</param>
    /// <param name="infoHeading">Heading above <see cref="StatusView.InfoLines"/>; a host may name it for its own vocabulary.</param>
    public static string Render(StatusView v, string infoHeading = "Details")
    {
        ArgumentNullException.ThrowIfNull(v);
        var sb = new StringBuilder();
        var name = Clean(v.DisplayName);
        var version = Clean(v.Version) + (v.Codename is { Length: > 0 } c ? $" \"{Clean(c)}\"" : string.Empty);
        sb.Append(name).Append("  ").AppendLine(version);
        sb.AppendLine(new string('=', Math.Max(name.Length + version.Length + 2, 20)));
        sb.Append("Up        ").AppendLine(Uptime(v.UptimeSeconds));
        sb.Append("Started   ").AppendLine(v.StartedAt.UtcDateTime.ToString("yyyy-MM-dd HH:mm 'UTC'", CultureInfo.InvariantCulture));
        var health = v.Health ?? HealthSummary.Unknown;
        sb.Append("Health    ").AppendLine(Clean(health.State));
        foreach (var check in health.Checks)
        {
            sb.Append("  ").Append(Clean(check.State).PadRight(9)).Append(Clean(check.Name));
            if (check.Detail is { Length: > 0 } d)
            {
                sb.Append(": ").Append(Clean(d));
            }

            sb.AppendLine();
        }

        sb.AppendLine();
        sb.AppendLine("Queues");
        if (v.Queues is not { Count: > 0 })
        {
            sb.AppendLine("  none reported");
        }
        else
        {
            var width = v.Queues.Max(q => Clean(q.Name).Length);
            foreach (var q in v.Queues)
            {
                sb.Append("  ").Append(Clean(q.Name).PadRight(width)).Append("  ").AppendLine(q.Depth.ToString(CultureInfo.InvariantCulture));
            }
        }

        sb.AppendLine();
        sb.AppendLine(Clean(infoHeading));
        foreach (var line in v.InfoLines)
        {
            sb.Append("  ").AppendLine(Clean(line));
        }

        return sb.ToString();
    }

    /// <summary>Formats seconds as <c>1d 2h 3m</c>, <c>2h 3m</c> or <c>3m 4s</c>. Negative values count as zero.</summary>
    public static string Uptime(long seconds)
    {
        var t = TimeSpan.FromSeconds(Math.Max(seconds, 0));
        return t.TotalDays >= 1
            ? $"{(int)t.TotalDays}d {t.Hours}h {t.Minutes}m"
            : t.TotalHours >= 1 ? $"{t.Hours}h {t.Minutes}m" : $"{t.Minutes}m {t.Seconds}s";
    }

    /// <summary>Text from outside is data: control characters (including escape sequences) become '?', so it cannot move the cursor or recolour the terminal.</summary>
    public static string Clean(string? s) =>
        string.IsNullOrEmpty(s) ? string.Empty : string.Create(s.Length, s, static (dst, src) =>
        {
            for (var i = 0; i < dst.Length; i++)
            {
                dst[i] = char.IsControl(src[i]) ? '?' : src[i];
            }
        });
}
