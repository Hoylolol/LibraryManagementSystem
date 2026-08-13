using Modules.Model;

namespace Modules.Services
{
    public interface IAuthorService
    {
        public Task<EndpointResponse> InquiryAll();
        public Task<EndpointResponse> Insert(AuthorRequest request);
        public Task<EndpointResponse> Update(AuthorRequest request);
        public Task<EndpointResponse> Delete(AuthorRequest request);
    }
}