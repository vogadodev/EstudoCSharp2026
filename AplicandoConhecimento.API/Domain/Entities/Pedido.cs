namespace AplicandoConhecimento.API.Domain.Entities
{
    public class Pedido
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public DateTime DataPedido { get; set; }
        public decimal Total { get; set; }
        public List<ItemPedido> Itens { get; set; } = new();
    }
}
