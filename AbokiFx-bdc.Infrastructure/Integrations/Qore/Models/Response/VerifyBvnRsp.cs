using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Infrastructure.Integrations.Qore.Models.Response
{
    public class VerifyBvnRsp
    {
        public int id { get; set; }
        public Applicant applicant { get; set; }
        public Summary summary { get; set; }
        public Status status { get; set; }
        public Bvn bvn { get; set; }
    }
    public class Bvn
    {
        public string bvn { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string middlename { get; set; }
        public string birthdate { get; set; }
        public string gender { get; set; }
        public string phone { get; set; }
        public string photo { get; set; }
        public string lga_of_residence { get; set; }
        public string marital_status { get; set; }
        public string nationality { get; set; }
        public string residential_address { get; set; }
        public string state_of_residence { get; set; }
        public string email { get; set; }
        public string enrollment_bank { get; set; }
        public string watch_listed { get; set; }
    }

}
