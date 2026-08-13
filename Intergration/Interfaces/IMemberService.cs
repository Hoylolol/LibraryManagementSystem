using Modules.Model;

namespace Modules.Interfaces
{
    public interface IMemberService
    {
        public Task<EndpointResponse> InquiryAll();
        public Task<EndpointResponse> Insert(MemberRequest request);
        public Task<EndpointResponse> Update(MemberRequest request);
        public Task<EndpointResponse> Delete(MemberRequest request);
    }
}