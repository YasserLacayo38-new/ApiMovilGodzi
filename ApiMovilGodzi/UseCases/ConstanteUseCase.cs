using ApiMovilGodzi.Models;
using ApiMovilGodzi.Repository;

namespace ApiMovilGodzi.UseCases;

public class ConstanteUseCase
{
    private readonly ConstanteRepository _repository;
    public ConstanteUseCase(ConstanteRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<IEnumerable<Constante>>> GetAllActivosAsync()
    {
        try
        {
            var result = await _repository.GetActivosAsync();
            return Result<IEnumerable<Constante>>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<Constante>>.Failure(ex.Message);
        }
    }
}
