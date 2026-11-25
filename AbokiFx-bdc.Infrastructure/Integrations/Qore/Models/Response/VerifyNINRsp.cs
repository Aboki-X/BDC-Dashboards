namespace AbokiFx_bdc.Infrastructure.Integrations.Qore.Models.Response
{
    public class VerifyNINRsp
    {
        public string Id { get; set; }
        public Applicant Applicant { get; set; }
        public Summary Summary { get; set; }
        public Status Status { get; set; }
        public VNin Nin { get; set; }
    }

    public class VNin
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Middlename { get; set; }
        public string Birthdate { get; set; }
        public string Gender { get; set; }
        public string Phone { get; set; }
        public string vNin { get; set; }
        public string Photo { get; set; }
    }
}
