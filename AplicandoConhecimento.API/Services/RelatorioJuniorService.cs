using AplicandoConhecimento.API.Domain.DTOs;
using System;
using System.Diagnostics;

namespace AplicandoConhecimento.API.Services
{
    public class RelatorioJuniorService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<RelatorioJuniorService> _logger;

        public RelatorioJuniorService(AppDbContext context, ILogger<RelatorioJuniorService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<RelatorioVendasDto>> GerarRelatorioLento()
        {
            var sw = Stopwatch.StartNew();

            // ERRO 1: Trazendo TODOS os dados para a memória (Select * sem filtro)
            // Isso explode a memória RAM se tiver milhões de linhas.
            var pedidos = await _context.Pedidos.ToListAsync();
            var clientes = await _context.Clientes.ToListAsync();
            var itens = await _context.ItensPedido.ToListAsync();
            var produtos = await _context.Produtos.ToListAsync();

            var relatorio = new List<RelatorioVendasDto>();

            // ERRO 2: Complexidade O(N^2) ou pior. Loops aninhados com List.
            foreach (var pedido in pedidos)
            {
                // Busca linear (Lenta): Varrer a lista inteira pra achar 1 cliente
                var cliente = clientes.FirstOrDefault(c => c.Id == pedido.ClienteId);

                var dto = new RelatorioVendasDto
                {
                    PedidoId = pedido.Id,
                    NomeCliente = cliente?.Nome ?? "Desconhecido",
                    ValorTotal = pedido.Total,
                    Data = pedido.DataPedido
                };

                // Busca linear aninhada
                var itensDoPedido = itens.Where(i => i.PedidoId == pedido.Id).ToList();

                foreach (var item in itensDoPedido)
                {
                    // MAIS UMA busca linear dentro do loop
                    var prod = produtos.FirstOrDefault(p => p.Id == item.ProdutoId);
                    if (prod != null) dto.NomesProdutos.Add(prod.Nome);
                }

                relatorio.Add(dto);
            }

            sw.Stop();
            _logger.LogWarning($"[JUNIOR] Tempo: {sw.ElapsedMilliseconds}ms. Registros processados: {relatorio.Count}");
            return relatorio;
        }
    }
}
