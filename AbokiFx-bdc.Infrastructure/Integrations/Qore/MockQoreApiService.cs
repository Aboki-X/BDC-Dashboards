using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using Microsoft.Extensions.Logging;
using TechArt;

namespace AbokiFx_bdc.Infrastructure.Integrations.Qore
{
    public class MockQoreApiService : IQoreApiService
    {
        private readonly ILogger<MockQoreApiService> _logger;

        public MockQoreApiService(ILogger<MockQoreApiService> logger)
        {
            _logger = logger;
        }

        public Task<BaseResponse<VerifyBVNDto>> ValidateBVN(string firstname, string lastname, string bvn)
        {
            _logger.LogInformation("[MOCK QORE API] ValidateBVN called for {FirstName} {LastName} with BVN {BVN}", firstname, lastname, bvn);

            // Test scenario: BVN starting with "000" or equal to "00000000000" simulates validation failure
            if (string.IsNullOrWhiteSpace(bvn) || bvn.StartsWith("000") || bvn == "00000000000")
            {
                _logger.LogWarning("[MOCK QORE API] Simulating BVN validation failure for BVN {BVN}", bvn);
                var failResponse = new BaseResponse<VerifyBVNDto>()
                    .CreateResponse("BVN could not be validated against the provided name. Please try again.", false, null, 400);
                return Task.FromResult(failResponse);
            }

            var mockBvnDto = new VerifyBVNDto
            {
                Firstname = firstname ?? "John",
                Lastname = lastname ?? "Doe",
                Dob = "1990-01-01",
                status = "VERIFIED",
                bvn = new Bvndto
                {
                    bvn = bvn,
                    firstname = firstname ?? "John",
                    lastname = lastname ?? "Doe",
                    middlename = "Mock",
                    birthdate = "01-Jan-1990",
                    gender = "Male",
                    phone = "08012345678",
                    photo = "data:image/jpeg;base64,mockPhotoData",
                    lga_of_residence = "Ikeja",
                    marital_status = "Single",
                    nationality = "Nigerian",
                    residential_address = "123 Mock Street, Lagos",
                    state_of_residence = "Lagos",
                    email = "mock.user@example.com",
                    enrollment_bank = "058",
                    watch_listed = "NO"
                }
            };

            _logger.LogInformation("[MOCK QORE API] BVN validated successfully for BVN {BVN}", bvn);
            var successResponse = new BaseResponse<VerifyBVNDto>()
                .CreateResponse("BVN Validated successfully", true, mockBvnDto, 200);

            return Task.FromResult(successResponse);
        }

        public Task<BaseResponse<VerifyNINDto>> ValidateVNIN(string firstname, string lastname, string nin)
        {
            _logger.LogInformation("[MOCK QORE API] ValidateVNIN called for {FirstName} {LastName} with NIN {NIN}", firstname, lastname, nin);

            // Test scenario: NIN starting with "000" or equal to "00000000000" simulates validation failure
            if (string.IsNullOrWhiteSpace(nin) || nin.StartsWith("000") || nin == "00000000000")
            {
                _logger.LogWarning("[MOCK QORE API] Simulating NIN validation failure for NIN {NIN}", nin);
                var failResponse = new BaseResponse<VerifyNINDto>()
                    .CreateResponse("NIN could not be validated against the provided name. Please try again.", false, null, 400);
                return Task.FromResult(failResponse);
            }

            var mockNinDto = new VerifyNINDto
            {
                Id = Guid.NewGuid().ToString(),
                VNin = new VNinDto
                {
                    Firstname = firstname ?? "John",
                    Lastname = lastname ?? "Doe",
                    Middlename = "Mock",
                    Birthdate = "1990-01-01",
                    Gender = "Male",
                    Phone = "08012345678",
                    vNin = nin,
                    Photo = "data:image/jpeg;base64,mockPhotoData"
                }
            };

            _logger.LogInformation("[MOCK QORE API] NIN validated successfully for NIN {NIN}", nin);
            var successResponse = new BaseResponse<VerifyNINDto>()
                .CreateResponse("NIN Validated successfully", true, mockNinDto, 200);

            return Task.FromResult(successResponse);
        }
    }
}
