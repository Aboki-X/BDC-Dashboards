namespace AbokiFx_bdc.Infrastructure.Integrations.Qore.Models.Response
{
    public class Summary
    {
        public VninCheck v_nin_check { get; set; }
        public string cac_check { get; set; }
        public string tin_check { get; set; }
        public NubanCheck nuban_check { get; set; }
        public PassportNgCheck PassportNgCheck { get; set; }
        public VotersCardCheck VotersCardCheck { get; set; }
        public BvnCheck bvn_check { get; set; }
    }

    public class Applicant
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Dob { get; set; }
    }
    public class Status
    {
        public string state { get; set; }
        public string status { get; set; }
    }
    public class VninCheck
    {
        public string status { get; set; }
        public Dictionary<string, bool> fieldMatches { get; set; }
    }

    public class NubanCheck
    {
        public string status { get; set; }
        public FieldMatches fieldMatches { get; set; }
    }
    public class FieldMatches
    {
        public bool Firstname { get; set; }
        public bool Lastname { get; set; }
    }

    public class PassportNgCheck
    {
        public string Status { get; set; }
        public FieldMatches FieldMatches { get; set; }
    }
    public class VotersCardCheck
    {
        public string Status { get; set; }
        public FieldMatches FieldMatches { get; set; }
    }
    public class BvnCheck
    {
        public string status { get; set; }
        public Dictionary<string, bool> fieldMatches { get; set; }
    }

}
