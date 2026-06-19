namespace OHSRCChallenge.App.Data.Entities;

public class CommitteeEntity
{
    public int    CommitteeId           { get; set; }
    public string Name                  { get; set; } = string.Empty;
    public string Description           { get; set; } = string.Empty;
    public bool   IsActive              { get; set; }

    // ── Soft delete — never hard-delete records ───────────────────────
    public bool   IsDeleted             { get; set; }
    public int?   DeleteBy              { get; set; }
    public long?  DeleteTimestamp       { get; set; }

    // ── Audit fields ─────────────────────────────────────────────────
    public int    CreateBy              { get; set; }
    public long   CreateTimestamp       { get; set; }
    public int    LastUpdateBy          { get; set; }
    public long   LastUpdateTimestamp   { get; set; }
}
