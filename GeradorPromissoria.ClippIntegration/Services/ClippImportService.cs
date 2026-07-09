using System.IO;
using System.Windows;
using FirebirdSql.Data.FirebirdClient;
using GeradorPromissoria.ClippIntegration.Interfaces;
using GeradorPromissoria.ClippIntegration.Models;
using GeradorPromissoria.ClippIntegration.Repositories;

namespace GeradorPromissoria.ClippIntegration.Services;

public sealed class ClippImportService : IClippImportService
{
    private const int QuantidadePedidosRecentes = 10;
    private readonly IClippConfigurationService _configurationService;
    private readonly IClippConnectionFactory _connectionFactory;

    public ClippImportService()
        : this(new ClippConfigurationService(), new ClippConnectionFactory())
    {
    }

    internal ClippImportService(
        IClippConfigurationService configurationService,
        IClippConnectionFactory connectionFactory)
    {
        _configurationService = configurationService;
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<PedidoRecente>> ObterPedidosRecentesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var settings = await ObterConfiguracaoAsync(cancellationToken);

            if (settings is null)
            {
                return [];
            }

            var repository = new PedidoRepository(_connectionFactory, settings);
            return await repository.ObterRecentesAsync(QuantidadePedidosRecentes, cancellationToken);
        }
        catch (FbException ex)
        {
            MessageBox.Show(
                CriarMensagemErroConexao(ex, "Nao foi possivel conectar ao banco do Clipp."),
                "Integracao Clipp",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return [];
        }
        catch (IOException ex)
        {
            MessageBox.Show(
                $"Nao foi possivel acessar a configuracao da integracao com o Clipp.\n\n{ex.Message}",
                "Integracao Clipp",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return [];
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"A integracao com o Clipp encontrou um problema e foi desativada nesta inicializacao.\n\n{ex.Message}\n\nA aplicacao continuara aberta para preenchimento manual.",
                "Integracao Clipp",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return [];
        }
    }

    public async Task<IReadOnlyList<PedidoRecente>> ConsultarPedidosAsync(string termo, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(termo))
        {
            return await ObterPedidosRecentesAsync(cancellationToken);
        }

        try
        {
            var settings = await ObterConfiguracaoAsync(cancellationToken);

            if (settings is null)
            {
                return [];
            }

            var repository = new PedidoRepository(_connectionFactory, settings);
            return await repository.ConsultarAsync(termo, QuantidadePedidosRecentes, cancellationToken);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Nao foi possivel consultar os pedidos no Clipp.\n\n{ex.Message}",
                "Integracao Clipp",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return [];
        }
    }

    public async Task<EmitenteClipp?> ObterEmitenteAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var settings = await ObterConfiguracaoAsync(cancellationToken);

            if (settings is null)
            {
                return null;
            }

            var repository = new EmpresaRepository(_connectionFactory, settings);
            return await repository.ObterEmitenteAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                CriarMensagemErroConexao(ex, "Nao foi possivel carregar os dados do emitente no Clipp.") +
                    "\n\nO campo podera ser preenchido manualmente.",
                "Integracao Clipp",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return null;
        }
    }

    private async Task<ClippConnectionSettings?> ObterConfiguracaoAsync(CancellationToken cancellationToken)
    {
        var settings = await _configurationService.CarregarAsync(cancellationToken);

        if (settings is not null)
        {
            return settings;
        }

        MessageBox.Show(
            "O arquivo cmr.ini foi criado na pasta da aplicacao.\n\nPreencha a chave [FB] Database e reinicie a aplicacao para ativar a integracao com o Clipp.",
            "Integracao Clipp",
            MessageBoxButton.OK,
            MessageBoxImage.Information);

        return null;
    }

    private static string CriarMensagemErroConexao(Exception ex, string titulo)
    {
        if (ex.Message.Contains("unsupported on-disk structure", StringComparison.OrdinalIgnoreCase))
        {
            return $"{titulo}\n\n" +
                "A base do Clipp foi criada por uma versao diferente do Firebird da conexao configurada no cmr.ini.\n\n" +
                $"{ex.Message}\n\n" +
                "Confira a chave Database no cmr.ini e se a pasta FirebirdServico esta junto da aplicacao.";
        }

        if (ex.Message.Contains("Your user name and password are not defined", StringComparison.OrdinalIgnoreCase)
            || ex.Message.Contains("Error occurred during login", StringComparison.OrdinalIgnoreCase)
            || ex.Message.Contains("password", StringComparison.OrdinalIgnoreCase)
            || ex.Message.Contains("login", StringComparison.OrdinalIgnoreCase)
            || ex.Message.Contains("no permission", StringComparison.OrdinalIgnoreCase))
        {
            return $"{titulo}\n\n" +
                $"{ex.Message}\n\n" +
                "Se a base estiver em rede, confira se o Firebird do servidor esta ativo na porta configurada e verifique o firebird.log do servidor.";
        }

        return $"{titulo}\n\n{ex.Message}\n\nConfira a chave Database no cmr.ini e a pasta FirebirdServico que acompanha a aplicacao.";
    }
}
