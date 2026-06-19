namespace OHSRCChallenge.App.Models;

public class OvercommittedMember
{
    public int          UserId               { get; set; }
    public string       UserName             { get; set; } = string.Empty;
    public int          ActiveCommitteeCount { get; set; }
    public List<string> Committees           { get; set; } = new();
}
