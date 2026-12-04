using C3.Core.Entities;

namespace C3.Core.Interfaces;

public interface IEnvioRepository : IRepositoryBase<Envio>
{
    Task<List<Envio>> GetByPedidoIdAsync(int pedidoId);
}
