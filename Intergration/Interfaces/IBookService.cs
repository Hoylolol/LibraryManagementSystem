using Modules.Model;

namespace Modules.Interfaces
{
    public interface IBookService
    {
        public Task<EndpointResponse> InquiryAll();
        public Task<EndpointResponse> Insert(BookRequest request);
        public Task<EndpointResponse> Update(BookRequest request);
        public Task<EndpointResponse> Delete(BookRequest request);
    }
}