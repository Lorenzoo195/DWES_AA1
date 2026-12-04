using C3.Core.Entities;

namespace C3.Core.Interfaces;

public interface IPedidoRepository : IRepositoryBase<Pedido>
{
    Task<List<Pedido>> GetByClienteIdAsync(int clienteId);
}
