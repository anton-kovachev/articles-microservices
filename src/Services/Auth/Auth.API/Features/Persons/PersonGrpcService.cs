using Auth.Domain.Persons;
using Auth.Grpc;
using Auth.Persistence.Repositories;
using Mapster;
using ProtoBuf.Grpc;

namespace Auth.API.Features.Persons
{
    public class PersonGrpcService(PersonRepository _personRepository, GrpcTypeAdapterConfig _typeAdapterConfig) : IPersonService
    {
        public async ValueTask<GetPersonResponse> GetPersonByIdAsync(GetPersonByIdRequest request, CallContext context = default)
        {
            var person = Guard.NotFound(await _personRepository.GetByIdAsync(request.Id, context.CancellationToken));

            return new GetPersonResponse
            {
                PersonInfo = person.Adapt<PersonInfo>(_typeAdapterConfig)
            };
        }

        public async ValueTask<GetPersonResponse> GetPersonByUserIdAsync(GetPersonByUserIdRequest request, CallContext context = default)
        {
            var person = Guard.NotFound(await _personRepository.GetByUserIdAsync(request.UserId, context.CancellationToken));

            return new GetPersonResponse
            {
                PersonInfo = person.Adapt<PersonInfo>(_typeAdapterConfig)
            };
        }

        public async ValueTask<GetPersonResponse> GetPersonByEmailAsync(GetPersonByEmailRequest request, CallContext context = default)
        {
            var person = Guard.NotFound(await _personRepository.GetByEmailAsync(request.Email, context.CancellationToken));

            return new GetPersonResponse
            {
                PersonInfo = person.Adapt<PersonInfo>(_typeAdapterConfig)
            };
        }

        public async ValueTask<GetPersonResponse> GetOrCreatePersonAsync(CreatePersonRequest request, CallContext context = default)
        {
            var person = await _personRepository.GetByEmailAsync(request.Email, context.CancellationToken);

            if (person is null)
            {
                person = Person.Create(request);
                await _personRepository.SaveChangesAsync(context.CancellationToken);
            }

            return new GetPersonResponse
            {
                PersonInfo = person.Adapt<PersonInfo>(_typeAdapterConfig)
            };

        }
    }
}
