namespace AbokiFx_bdc.Application.Dto
{
    public class VerifyBVNDto
    {
        public Bvndto bvn { get; set; } = new Bvndto();
        public string status { get; set; } = string.Empty;
        public string Dob { get; set; } = string.Empty;
        public string Firstname { get; set; } = string.Empty;
        public string Lastname { get; set; } = string.Empty;
    }

    public class Bvndto
    {
        public string firstname { get; set; } = string.Empty;
        public string lastname { get; set; } = string.Empty;
        public string state_of_residence { get; set; } = string.Empty;
        public string marital_status { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public string birthdate { get; set; } = string.Empty;
        public string gender { get; set; } = string.Empty;
        public string middlename { get; set; } = string.Empty;
        public string watch_listed { get; set; } = string.Empty;
        public string phone { get; set; } = string.Empty;
        public string residential_address { get; set; } = string.Empty;
        public string enrollment_bank { get; set; } = string.Empty;
        public string lga_of_residence { get; set; } = string.Empty;
        public string nationality { get; set; } = string.Empty;
        public string photo { get; set; } = string.Empty;
        public string bvn { get; set; } = string.Empty;
    }

    public class VerifyNINDto
    {
        public string Id { get; set; } = string.Empty;
        public VNinDto VNin { get; set; } = new VNinDto();
    }

    public class VNinDto
    {
        public string Gender { get; set; } = string.Empty;
        public string Birthdate { get; set; } = string.Empty;
        public string Firstname { get; set; } = string.Empty;
        public string Lastname { get; set; } = string.Empty;
        public string Middlename { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
        public string vNin { get; set; } = string.Empty;
    }
}
