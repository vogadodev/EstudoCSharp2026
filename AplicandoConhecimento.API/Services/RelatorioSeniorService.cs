using AplicandoConhecimento.API.Domain.DTOs;
using System;
using System.Diagnostics;

namespace AplicandoConhecimento.API.Services
{
    public class RelatorioSeniorService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<RelatorioSeniorService> _logger;

        public RelatorioSeniorService(AppDbContext context, ILogger<RelatorioSeniorService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<RelatorioVendasDto>> GerarRelatorioRapido()
        {
            var sw = Stopwatch.StartNew();

            // 1. OTIMIZAÇÃO: AsNoTracking (EF não gasta memória rastreando mudanças)
            // Filtragem no Banco (Trazemos apenas o necessário)
            var dataCorte = DateTime.Now.AddDays(-30);

            var pedidos = await _context.Pedidos
                .AsNoTracking()
                .Where(p => p.DataPedido >= dataCorte) // Filtra no SQL
                .ToListAsync();

            // Extraímos IDs para buscar apenas dados relacionados (WHERE IN)
            // HashSet elimina duplicatas instantaneamente
            var clientesIds = new HashSet<int>(pedidos.Select(p => p.ClienteId));
            var pedidosIds = new HashSet<int>(pedidos.Select(p => p.Id));

            // Buscamos dados auxiliares filtrados
            var clientes = await _context.Clientes
                .AsNoTracking()
                .Where(c => clientesIds.Contains(c.Id))
                .ToListAsync();

            var itens = await _context.ItensPedido
                .AsNoTracking()
                .Where(i => pedidosIds.Contains(i.PedidoId))
                .ToListAsync();

            var produtosIds = new HashSet<int>(itens.Select(i => i.ProdutoId));
            var produtos = await _context.Produtos
                .AsNoTracking()
                .Where(p => produtosIds.Contains(p.Id))
                .ToListAsync();

            // --- A MÁGICA DAS COLEÇÕES ---

            // 2. DICTIONARY: Transformamos listas em tabelas de Hash para busca O(1)
            // Custo de busca: Instantâneo
            var clientesDict = clientes.ToDictionary(c => c.Id, c => c.Nome);
            var produtosDict = produtos.ToDictionary(p => p.Id, p => p.Nome);

            // 3. LOOKUP: Similar ao Dictionary, mas permite múltiplos valores por chave (1 Pedido -> N Itens)
            var itensPorPedido = itens.ToLookup(i => i.PedidoId);

            var relatorio = new List<RelatorioVendasDto>(pedidos.Count); // Capacidade inicial definida para evitar redimensionamento

            // Processamento em Memória (Agora é muito rápido)
            foreach (var pedido in pedidos)
            {
                // Busca O(1) no Dictionary
                clientesDict.TryGetValue(pedido.ClienteId, out string nomeCliente);

                var dto = new RelatorioVendasDto
                {
                    PedidoId = pedido.Id,
                    NomeCliente = nomeCliente ?? "Desconhecido",
                    ValorTotal = pedido.Total,
                    Data = pedido.DataPedido
                };

                // Busca O(1) no Lookup para pegar itens do pedido
                foreach (var item in itensPorPedido[pedido.Id])
                {
                    // Busca O(1) no Dictionary de produtos
                    if (produtosDict.TryGetValue(item.ProdutoId, out string nomeProd))
                    {
                        dto.NomesProdutos.Add(nomeProd);
                    }
                }

                relatorio.Add(dto);
            }

            sw.Stop();
            _logger.LogInformation($"[SENIOR] Tempo: {sw.ElapsedMilliseconds}ms. Registros: {relatorio.Count}");
            return relatorio;
        }
    }
}
