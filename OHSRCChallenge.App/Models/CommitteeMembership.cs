namespace OHSRCChallenge.App.Models;

public class CommitteeMembership
{
    public int    UserId        { get; set; }
    public string UserName      { get; set; } = string.Empty;
    public int    CommitteeId   { get; set; }
    public string CommitteeName { get; set; } = string.Empty;
    public bool   IsActive      { get; set; }
}
