using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Infrastructure.Integrations.Qore.Contracts;
using AbokiFx_bdc.Infrastructure.Integrations.Qore.Models.Requests;
using AbokiFx_bdc.Infrastructure.Mappings;
using Microsoft.Extensions.Logging;
using TechArt;

namespace AbokiFx_bdc.Infrastructure.Integrations.Qore
{
    public class QoreApiService : IQoreApiService
    {
        private readonly ILogger<QoreApiService> _logger;
        private readonly IQoreApi _qoreApi;

        public QoreApiService(ILogger<QoreApiService> logger, IQoreApi qoreApi)
        {
            _logger = logger;
            _qoreApi = qoreApi;
        }

        public async Task<BaseResponse<VerifyBVNDto>> ValidateBVN(string firstname, string lastname, string bvn)
        {
            var body = new VerifyBVNReq
            {
                firstname = firstname,
                lastname = lastname,
            };

            var response = await _qoreApi.ValidateBVN(bvn, body);
            _logger.LogInformation($"Bvn validation request returned {response.ResponseMessage}");

            int statusCode = (int)response.ResponseMessage.StatusCode;
            if (!response.ResponseMessage.IsSuccessStatusCode)
            {
                return new BaseResponse<VerifyBVNDto>()
                    .CreateResponse("BVN could not be validated", false, null, statusCode);
            }

            var result = response.GetContent();

            var mappedResult = ApiMapper.MapToValidateBVNDto(result);

            if (result.summary.bvn_check.status.Equals("NO_MATCH"))
            {
                return new BaseResponse<VerifyBVNDto>()
                    .CreateResponse("BVN could not be validated against the provided name. Please try again.", false, null, statusCode);
            }

            return new BaseResponse<VerifyBVNDto>()
                .CreateResponse("BVN Validated successfully", true, mappedResult, statusCode);


        }

        public async Task<BaseResponse<VerifyNINDto>> ValidateVNIN(string firstname, string lastname, string nin)
        {
            var body = new VerifyNINReq
            {
                firstname = firstname,
                lastname = lastname,
            };

            var response = await _qoreApi.ValidateNIN(nin, body);
            _logger.LogInformation($"NIN validation request returned {response.ResponseMessage}");

            int statusCode = (int)response.ResponseMessage.StatusCode;
            if (!response.ResponseMessage.IsSuccessStatusCode)
            {
                return new BaseResponse<VerifyNINDto>()
                    .CreateResponse("NIN could not be validated", false, null, statusCode);
            }

            var result = response.GetContent();
            var mappedResult = ApiMapper.MapToValidateNINDto(result);

            if (result?.Status != null && result.Status.status.Equals("id_mismatch", StringComparison.OrdinalIgnoreCase))
            {
                return new BaseResponse<VerifyNINDto>()
                    .CreateResponse("NIN could not be validated against the provided name. Please try again.", false, null, statusCode);
            }

            return new BaseResponse<VerifyNINDto>()
                .CreateResponse("NIN Validated successfully", true, mappedResult, statusCode);


        }
    }
}
