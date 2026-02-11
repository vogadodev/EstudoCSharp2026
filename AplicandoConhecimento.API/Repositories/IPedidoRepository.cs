using AplicandoConhecimento.API.Domain.Entities;

namespace AplicandoConhecimento.API.Repositories
{
    public interface IPedidoRepository
    {
        // Método não otimizado (traz tudo)
        Task<List<Pedido>> GetAllPedidosSemFiltroAsync();
        Task<List<ItemPedido>> GetAllItensAsync();

        // Métodos otimizados (consulta focada)
        Task<List<Pedido>> GetPedidosDoUltimoMesAsync();
        Task<List<ItemPedido>> GetItensDoUltimoMesAsync(List<int> pedidoIds);
    }
}
