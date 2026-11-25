using AbokiFx_bdc.Infrastructure.Integrations.Qore.Models.Requests;
using AbokiFx_bdc.Infrastructure.Integrations.Qore.Models.Response;
using RestEase;

namespace AbokiFx_bdc.Infrastructure.Integrations.Qore.Contracts
{
    public interface IQoreApi
    {
        [Post("v1/ng/identities/bvn-basic/{bvn}")]
        public Task<Response<VerifyBvnRsp>> ValidateBVN([Path] string bvn, [Body] VerifyBVNReq request);

        [Post("v1/ng/identities/nin/{vnin}")]
        public Task<Response<VerifyNINRsp>> ValidateNIN([Path] string vnin, [Body] VerifyNINReq request);
    }
}
