using SGCM.Domain.Entities;
using SGCM.Persistence.Repositories;

namespace SGCM.Application.Services;

public class UserService
{
    private readonly UserRepository _repository;

    public UserService(UserRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<User>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }
}