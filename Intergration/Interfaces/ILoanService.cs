using Modules.Model;

namespace Modules.Interfaces
{
    public interface ILoanService
    {
        public Task<EndpointResponse> InquiryAll();
        public Task<EndpointResponse> Insert(LoanRequest request);
        public Task<EndpointResponse> Return(LoanRequest request);
        public Task<EndpointResponse> Delete(LoanRequest request);
    }
}