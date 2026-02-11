namespace AplicandoConhecimento.API.Domain.DTOs
{
    public class RelatorioVendasDto
    {
        public int PedidoId { get; set; }
        public string NomeCliente { get; set; }
        public DateTime Data { get; set; }
        public int QtdItens { get; set; }
        public decimal ValorTotal { get; set; }
        public List<string> NomesProdutos { get; set; } = new();
    }
}
