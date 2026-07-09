using System.Globalization;
using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GeradorPromissoria.ClippIntegration.Interfaces;
using GeradorPromissoria.ClippIntegration.Models;
using GeradorPromissoria.Models;
using GeradorPromissoria.Services;

namespace GeradorPromissoria.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly IPdfService _pdfService;
    private readonly IValorPorExtensoService _valorPorExtensoService;
    private readonly IDialogService _dialogService;
    private readonly IClippImportService _clippImportService;

    private string _emitente = string.Empty;
    private string _cidadeEmitente = string.Empty;
    private bool _emitenteEditavel = true;
    private string _nomeDevedor = string.Empty;
    private string _cpf = string.Empty;
    private string _rg = string.Empty;
    private string _endereco = string.Empty;
    private string _numero = string.Empty;
    private string _valor = string.Empty;
    private string _valorExtenso = "zero reais";
    private DateTime? _dataEmissao = DateTime.Today;
    private DateTime? _dataVencimento = DateTime.Today;
    private string _localPagamento = string.Empty;
    private string _observacoesPromissoria = string.Empty;
    private string _mensagemValidacao = string.Empty;
    private PedidoRecente? _pedidoSelecionado;
    private bool _carregandoPedidos;
    private string _termoConsultaPedidos = string.Empty;
    private string _parcelasImportadasResumo = string.Empty;
    private DocumentoOptionViewModel? _documentoSelecionado;
    private string _reciboRecebemosDe = string.Empty;
    private string _reciboCpfCnpj = string.Empty;
    private string _reciboValor = string.Empty;
    private string _reciboValorExtenso = "zero reais";
    private string _reciboReferenteA = string.Empty;
    private string _reciboLocal = string.Empty;
    private DateTime? _reciboData = DateTime.Today;
    private string _reciboObservacoes = string.Empty;

    public MainViewModel(
        IPdfService pdfService,
        IValorPorExtensoService valorPorExtensoService,
        IDialogService dialogService,
        IClippImportService clippImportService)
    {
        _pdfService = pdfService;
        _valorPorExtensoService = valorPorExtensoService;
        _dialogService = dialogService;
        _clippImportService = clippImportService;

        DocumentosDisponiveis =
        [
            new DocumentoOptionViewModel(DocumentoIds.NotaPromissoria, "Nota Promissoria"),
            new DocumentoOptionViewModel(DocumentoIds.Recibo, "Recibo")
        ];
        DocumentoSelecionado = DocumentosDisponiveis[0];

        GerarPdfCommand = new RelayCommand(GerarPdf);
        LimparCommand = new RelayCommand(Limpar);
        FecharCommand = new RelayCommand(_dialogService.FecharAplicacao);
        CarregarPedidosRecentesCommand = new AsyncRelayCommand(CarregarPedidosRecentesAsync);
        ConsultarPedidosCommand = new AsyncRelayCommand(ConsultarPedidosAsync);
        ImportarPedidoSelecionadoCommand = new RelayCommand(ImportarPedidoSelecionado);
    }

    public IRelayCommand GerarPdfCommand { get; }
    public IRelayCommand LimparCommand { get; }
    public IRelayCommand FecharCommand { get; }
    public IAsyncRelayCommand CarregarPedidosRecentesCommand { get; }
    public IAsyncRelayCommand ConsultarPedidosCommand { get; }
    public IRelayCommand ImportarPedidoSelecionadoCommand { get; }
    public IReadOnlyList<DocumentoOptionViewModel> DocumentosDisponiveis { get; }
    public ObservableCollection<PedidoRecente> PedidosRecentes { get; } = [];
    public ObservableCollection<ReciboParcelaViewModel> ReciboParcelas { get; } = [];

    public string Emitente
    {
        get => _emitente;
        set => SetProperty(ref _emitente, value);
    }

    public string CidadeEmitente
    {
        get => _cidadeEmitente;
        set => SetProperty(ref _cidadeEmitente, value);
    }

    public bool EmitenteEditavel
    {
        get => _emitenteEditavel;
        private set
        {
            if (SetProperty(ref _emitenteEditavel, value))
            {
                OnPropertyChanged(nameof(EmitenteSomenteLeitura));
            }
        }
    }

    public bool EmitenteSomenteLeitura => !EmitenteEditavel;

    public string NomeDevedor
    {
        get => _nomeDevedor;
        set => SetProperty(ref _nomeDevedor, value);
    }

    public string CPF
    {
        get => _cpf;
        set => SetProperty(ref _cpf, value);
    }

    public string RG
    {
        get => _rg;
        set => SetProperty(ref _rg, value);
    }

    public string Endereco
    {
        get => _endereco;
        set => SetProperty(ref _endereco, value);
    }

    public string Numero
    {
        get => _numero;
        set => SetProperty(ref _numero, value);
    }

    public string Valor
    {
        get => _valor;
        set
        {
            if (SetProperty(ref _valor, value))
            {
                AtualizarValorExtenso();
            }
        }
    }

    public string ValorExtenso
    {
        get => _valorExtenso;
        private set => SetProperty(ref _valorExtenso, value);
    }

    public DateTime? DataEmissao
    {
        get => _dataEmissao;
        set => SetProperty(ref _dataEmissao, value);
    }

    public DateTime? DataVencimento
    {
        get => _dataVencimento;
        set => SetProperty(ref _dataVencimento, value);
    }

    public string LocalPagamento
    {
        get => _localPagamento;
        set => SetProperty(ref _localPagamento, value);
    }

    public string ObservacoesPromissoria
    {
        get => _observacoesPromissoria;
        set => SetProperty(ref _observacoesPromissoria, value);
    }

    public string MensagemValidacao
    {
        get => _mensagemValidacao;
        private set
        {
            if (SetProperty(ref _mensagemValidacao, value))
            {
                OnPropertyChanged(nameof(MensagemValidacaoVisibilidade));
            }
        }
    }

    public Visibility MensagemValidacaoVisibilidade =>
        string.IsNullOrWhiteSpace(MensagemValidacao) ? Visibility.Collapsed : Visibility.Visible;

    public PedidoRecente? PedidoSelecionado
    {
        get => _pedidoSelecionado;
        set => SetProperty(ref _pedidoSelecionado, value);
    }

    public bool CarregandoPedidos
    {
        get => _carregandoPedidos;
        private set => SetProperty(ref _carregandoPedidos, value);
    }

    public string TermoConsultaPedidos
    {
        get => _termoConsultaPedidos;
        set => SetProperty(ref _termoConsultaPedidos, value);
    }

    public string ParcelasImportadasResumo
    {
        get => _parcelasImportadasResumo;
        private set => SetProperty(ref _parcelasImportadasResumo, value);
    }

    public DocumentoOptionViewModel? DocumentoSelecionado
    {
        get => _documentoSelecionado;
        set
        {
            if (SetProperty(ref _documentoSelecionado, value))
            {
                OnPropertyChanged(nameof(DocumentoSelecionadoId));
                OnPropertyChanged(nameof(NotaPromissoriaVisibilidade));
                OnPropertyChanged(nameof(ReciboVisibilidade));
            }
        }
    }

    public string DocumentoSelecionadoId
    {
        get => DocumentoSelecionado?.Id ?? DocumentoIds.NotaPromissoria;
        set => DocumentoSelecionado = DocumentosDisponiveis.FirstOrDefault(documento => documento.Id == value)
            ?? DocumentosDisponiveis[0];
    }

    public Visibility NotaPromissoriaVisibilidade =>
        DocumentoSelecionadoId == DocumentoIds.NotaPromissoria ? Visibility.Visible : Visibility.Collapsed;

    public Visibility ReciboVisibilidade =>
        DocumentoSelecionadoId == DocumentoIds.Recibo ? Visibility.Visible : Visibility.Collapsed;

    public string ReciboRecebemosDe
    {
        get => _reciboRecebemosDe;
        set => SetProperty(ref _reciboRecebemosDe, value);
    }

    public string ReciboCpfCnpj
    {
        get => _reciboCpfCnpj;
        set => SetProperty(ref _reciboCpfCnpj, value);
    }

    public string ReciboValor
    {
        get => _reciboValor;
        set
        {
            if (SetProperty(ref _reciboValor, value))
            {
                AtualizarReciboValorExtenso();
            }
        }
    }

    public string ReciboValorExtenso
    {
        get => _reciboValorExtenso;
        private set => SetProperty(ref _reciboValorExtenso, value);
    }

    public string ReciboReferenteA
    {
        get => _reciboReferenteA;
        set => SetProperty(ref _reciboReferenteA, value);
    }

    public string ReciboLocal
    {
        get => _reciboLocal;
        set => SetProperty(ref _reciboLocal, value);
    }

    public DateTime? ReciboData
    {
        get => _reciboData;
        set => SetProperty(ref _reciboData, value);
    }

    public string ReciboObservacoes
    {
        get => _reciboObservacoes;
        set => SetProperty(ref _reciboObservacoes, value);
    }

    public async Task InicializarAsync()
    {
        try
        {
            await CarregarEmitenteAsync();
            await CarregarPedidosRecentesAsync();
        }
        catch (Exception ex)
        {
            _dialogService.ExibirErro(
                $"Nao foi possivel carregar os pedidos recentes do Clipp.\n\n{ex.Message}\n\nA aplicacao continuara aberta para preenchimento manual.",
                "Integracao Clipp");
        }
    }

    private void GerarPdf()
    {
        if (DocumentoSelecionadoId == DocumentoIds.Recibo)
        {
            GerarReciboPdf();
            return;
        }

        GerarNotaPromissoriaPdf();
    }

    private void GerarNotaPromissoriaPdf()
    {
        if (!TryCriarPromissorias(out var promissorias, out var erro))
        {
            MensagemValidacao = erro;
            _dialogService.ExibirErro(erro, "Validacao");
            return;
        }

        MensagemValidacao = string.Empty;
        var nomeArquivo = promissorias.Count == 1
            ? $"nota-promissoria-{promissorias[0].Numero}.pdf"
            : $"notas-promissorias-{Numero.Trim()}.pdf";
        var caminho = _dialogService.SelecionarCaminhoPdf(nomeArquivo);

        if (string.IsNullOrWhiteSpace(caminho))
        {
            return;
        }

        try
        {
            _pdfService.Gerar(promissorias, caminho);

            if (_dialogService.Confirmar("PDF gerado com sucesso. Deseja abrir o arquivo agora?", "Nota promissoria"))
            {
                _dialogService.AbrirArquivo(caminho);
            }
        }
        catch (Exception ex)
        {
            _dialogService.ExibirErro($"Nao foi possivel gerar o PDF.\n\n{ex.Message}", "Erro");
        }
    }

    private void GerarReciboPdf()
    {
        if (!TryCriarRecibos(out var recibos, out var erro))
        {
            MensagemValidacao = erro;
            _dialogService.ExibirErro(erro, "Validacao");
            return;
        }

        MensagemValidacao = string.Empty;
        var nomeArquivo = recibos.Count == 1
            ? $"recibo-pedido-{recibos[0].NumeroPedido}-parcela-{recibos[0].NumeroParcela:D2}.pdf"
            : $"recibos-pedido-{Numero.Trim()}.pdf";
        var caminho = _dialogService.SelecionarCaminhoPdf(nomeArquivo);

        if (string.IsNullOrWhiteSpace(caminho))
        {
            return;
        }

        try
        {
            _pdfService.GerarRecibos(recibos, caminho);

            if (_dialogService.Confirmar("PDF gerado com sucesso. Deseja abrir o arquivo agora?", "Recibo"))
            {
                _dialogService.AbrirArquivo(caminho);
            }
        }
        catch (Exception ex)
        {
            _dialogService.ExibirErro($"Nao foi possivel gerar o PDF.\n\n{ex.Message}", "Erro");
        }
    }

    private void Limpar()
    {
        NomeDevedor = string.Empty;
        CPF = string.Empty;
        RG = string.Empty;
        Endereco = string.Empty;
        Numero = string.Empty;
        Valor = string.Empty;
        DataEmissao = DateTime.Today;
        DataVencimento = DateTime.Today;
        LocalPagamento = CidadeEmitente;
        ObservacoesPromissoria = string.Empty;
        ParcelasImportadasResumo = string.Empty;
        ReciboRecebemosDe = string.Empty;
        ReciboCpfCnpj = string.Empty;
        ReciboValor = string.Empty;
        ReciboReferenteA = string.Empty;
        ReciboLocal = CidadeEmitente;
        ReciboData = DateTime.Today;
        ReciboObservacoes = string.Empty;
        ReciboParcelas.Clear();
        MensagemValidacao = string.Empty;
    }

    private async Task CarregarPedidosRecentesAsync()
    {
        try
        {
            CarregandoPedidos = true;
            PedidosRecentes.Clear();
            TermoConsultaPedidos = string.Empty;

            var pedidos = await _clippImportService.ObterPedidosRecentesAsync();

            AtualizarListaPedidos(pedidos);
        }
        catch (Exception ex)
        {
            _dialogService.ExibirErro(
                $"Nao foi possivel atualizar os pedidos recentes.\n\n{ex.Message}",
                "Integracao Clipp");
        }
        finally
        {
            CarregandoPedidos = false;
        }
    }

    private async Task ConsultarPedidosAsync()
    {
        try
        {
            CarregandoPedidos = true;
            PedidosRecentes.Clear();

            var pedidos = await _clippImportService.ConsultarPedidosAsync(TermoConsultaPedidos);
            AtualizarListaPedidos(pedidos);
        }
        catch (Exception ex)
        {
            _dialogService.ExibirErro(
                $"Nao foi possivel consultar os pedidos.\n\n{ex.Message}",
                "Integracao Clipp");
        }
        finally
        {
            CarregandoPedidos = false;
        }
    }

    private void AtualizarListaPedidos(IEnumerable<PedidoRecente> pedidos)
    {
        foreach (var pedido in pedidos)
        {
            PedidosRecentes.Add(pedido);
        }
    }

    private async Task CarregarEmitenteAsync()
    {
        var emitente = await _clippImportService.ObterEmitenteAsync();

        if (emitente is null)
        {
            EmitenteEditavel = true;
            return;
        }

        if (string.IsNullOrWhiteSpace(Emitente))
        {
            Emitente = string.IsNullOrWhiteSpace(emitente.Nome) ? emitente.NomeFantasia : emitente.Nome;
        }

        if (string.IsNullOrWhiteSpace(CidadeEmitente))
        {
            CidadeEmitente = emitente.Cidade;
        }

        EmitenteEditavel = false;
        SugerirLocalPagamento();
    }

    private void ImportarPedidoSelecionado()
    {
        try
        {
            ImportarPedidoSelecionadoCore();
        }
        catch (Exception ex)
        {
            MensagemValidacao = "Nao foi possivel importar o pedido selecionado.";
            _dialogService.ExibirErro(
                $"Nao foi possivel importar o pedido selecionado.\n\n{ex.Message}",
                "Integracao Clipp");
        }
    }

    private void ImportarPedidoSelecionadoCore()
    {
        if (PedidoSelecionado is null)
        {
            return;
        }

        NomeDevedor = PedidoSelecionado.Cliente;
        CPF = PedidoSelecionado.CpfCnpj;
        RG = PedidoSelecionado.Rg;
        Endereco = PedidoSelecionado.Endereco;
        Numero = PedidoSelecionado.Numero;
        Valor = PedidoSelecionado.ValorTotal.ToString("N2", new CultureInfo("pt-BR"));
        ParcelasImportadasResumo = FormatarParcelas(PedidoSelecionado.Parcelas);
        SugerirLocalPagamento();
        PrepararRecibo(PedidoSelecionado);

        if (PedidoSelecionado.Parcelas.Count > 0)
        {
            DataVencimento = PedidoSelecionado.Parcelas[0].DataVencimento;
        }
    }

    private bool TryCriarPromissorias(out IReadOnlyList<PromissoriaModel> promissorias, out string erro)
    {
        promissorias = [];

        if (!TryCriarPromissoria(out var promissoriaBase, out erro))
        {
            return false;
        }

        if (PedidoSelecionado?.Numero == Numero.Trim()
            && PedidoSelecionado.Parcelas.Count > 1)
        {
            promissorias = PedidoSelecionado.Parcelas
                .Select((parcela, index) => new PromissoriaModel
                {
                    Numero = $"{promissoriaBase.Numero}-{index + 1:D2}",
                    Emitente = promissoriaBase.Emitente,
                    CidadeEmitente = promissoriaBase.CidadeEmitente,
                    NomeDevedor = promissoriaBase.NomeDevedor,
                    CPF = promissoriaBase.CPF,
                    RG = promissoriaBase.RG,
                    Endereco = promissoriaBase.Endereco,
                    Valor = parcela.Valor,
                    ValorExtenso = _valorPorExtensoService.Converter(parcela.Valor),
                    DataEmissao = promissoriaBase.DataEmissao,
                    DataVencimento = parcela.DataVencimento,
                    LocalPagamento = promissoriaBase.LocalPagamento,
                    Observacoes = promissoriaBase.Observacoes
                })
                .ToList();
            return true;
        }

        promissorias = [promissoriaBase];
        return true;
    }

    private bool TryCriarRecibos(out IReadOnlyList<ReciboModel> recibos, out string erro)
    {
        recibos = [];

        if (PedidoSelecionado is null || PedidoSelecionado.Numero != Numero.Trim())
        {
            erro = "Importe um pedido antes de gerar recibos.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(ReciboRecebemosDe))
        {
            erro = "Informe o campo Recebemos de.";
            return false;
        }

        if (ReciboData is null)
        {
            erro = "Informe a data do recibo.";
            return false;
        }

        var parcelasSelecionadas = ReciboParcelas.Where(parcela => parcela.Selecionada).ToList();

        if (parcelasSelecionadas.Count == 0)
        {
            erro = "Selecione ao menos uma parcela para gerar o recibo.";
            return false;
        }

        recibos = parcelasSelecionadas
            .Select(parcela =>
            {
                var valor = parcelasSelecionadas.Count == 1 && TryParseValor(ReciboValor, out var valorEditado)
                    ? valorEditado
                    : parcela.Valor;
                return new ReciboModel
                {
                    RecebemosDe = ReciboRecebemosDe.Trim(),
                    CpfCnpj = ReciboCpfCnpj.Trim(),
                    Valor = valor,
                    ValorExtenso = _valorPorExtensoService.Converter(valor),
                    ReferenteA = MontarReferenteA(parcela).Trim(),
                    Local = ReciboLocal.Trim(),
                    Data = ReciboData.Value,
                    Observacoes = ReciboObservacoes.Trim(),
                    Emitente = Emitente.Trim(),
                    NumeroPedido = PedidoSelecionado.Numero,
                    NumeroParcela = parcela.NumeroParcela
                };
            })
            .ToList();

        erro = string.Empty;
        return true;
    }

    private bool TryCriarPromissoria(out PromissoriaModel promissoria, out string erro)
    {
        promissoria = new PromissoriaModel();

        if (string.IsNullOrWhiteSpace(Emitente))
        {
            erro = "Informe o nome ou razao social do emitente.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(NomeDevedor))
        {
            erro = "Informe o nome do devedor.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(Numero))
        {
            erro = "Informe o numero da promissoria.";
            return false;
        }

        if (!TryParseValor(out var valor) || valor <= 0)
        {
            erro = "Informe um valor monetario maior que zero.";
            return false;
        }

        if (DataEmissao is null)
        {
            erro = "Informe a data de emissao.";
            return false;
        }

        if (DataVencimento is null)
        {
            erro = "Informe a data de vencimento.";
            return false;
        }

        promissoria = new PromissoriaModel
        {
            Numero = Numero.Trim(),
            Emitente = Emitente.Trim(),
            CidadeEmitente = CidadeEmitente.Trim(),
            NomeDevedor = NomeDevedor.Trim(),
            CPF = CPF.Trim(),
            RG = RG.Trim(),
            Endereco = Endereco.Trim(),
            Valor = valor,
            ValorExtenso = _valorPorExtensoService.Converter(valor),
            DataEmissao = DataEmissao.Value,
            DataVencimento = DataVencimento.Value,
            LocalPagamento = LocalPagamento.Trim(),
            Observacoes = ObservacoesPromissoria.Trim()
        };

        erro = string.Empty;
        return true;
    }

    private void AtualizarValorExtenso()
    {
        try
        {
            ValorExtenso = TryParseValor(out var valor) && valor >= 0
                ? _valorPorExtensoService.Converter(valor)
                : "Valor invalido";
        }
        catch
        {
            ValorExtenso = "Valor invalido";
        }
    }

    private void AtualizarReciboValorExtenso()
    {
        try
        {
            ReciboValorExtenso = TryParseValor(ReciboValor, out var valor) && valor >= 0
                ? _valorPorExtensoService.Converter(valor)
                : "Valor invalido";
        }
        catch
        {
            ReciboValorExtenso = "Valor invalido";
        }
    }

    private bool TryParseValor(out decimal valor)
    {
        return TryParseValor(Valor, out valor);
    }

    private static bool TryParseValor(string textoValor, out decimal valor)
    {
        var texto = textoValor.Replace("R$", string.Empty, StringComparison.OrdinalIgnoreCase).Trim();
        return decimal.TryParse(texto, NumberStyles.Currency, new CultureInfo("pt-BR"), out valor);
    }

    private void SugerirLocalPagamento()
    {
        if (string.IsNullOrWhiteSpace(LocalPagamento) && !string.IsNullOrWhiteSpace(CidadeEmitente))
        {
            LocalPagamento = CidadeEmitente;
        }
    }

    private void PrepararRecibo(PedidoRecente pedido)
    {
        ReciboParcelas.Clear();
        ReciboRecebemosDe = pedido.Cliente;
        ReciboCpfCnpj = pedido.CpfCnpj;
        ReciboLocal = CidadeEmitente;
        ReciboData = DateTime.Today;
        ReciboObservacoes = string.Empty;
        var parcelas = pedido.Parcelas ?? [];
        ReciboValor = parcelas.Count == 1
            ? parcelas[0].Valor.ToString("N2", new CultureInfo("pt-BR"))
            : pedido.ValorTotal.ToString("N2", new CultureInfo("pt-BR"));
        ReciboReferenteA = "Referente ao pagamento da parcela {parcela} do Pedido no {pedido}.";

        for (var i = 0; i < parcelas.Count; i++)
        {
            ReciboParcelas.Add(new ReciboParcelaViewModel(parcelas[i], i + 1));
        }
    }

    private string MontarReferenteA(ReciboParcelaViewModel parcela)
    {
        if (!string.IsNullOrWhiteSpace(ReciboReferenteA))
        {
            var texto = ReciboReferenteA
                .Replace("{parcela}", parcela.NumeroParcela.ToString("D2", CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase)
                .Replace("{pedido}", Numero.Trim(), StringComparison.OrdinalIgnoreCase);

            if (texto == ReciboReferenteA && ReciboParcelas.Count(item => item.Selecionada) > 1)
            {
                return $"{texto} Parcela {parcela.NumeroParcela:D2} do Pedido no {Numero.Trim()}.";
            }

            return texto;
        }

        return $"Referente ao pagamento da parcela {parcela.NumeroParcela:D2} do Pedido no {Numero.Trim()}.";
    }

    private static string FormatarParcelas(IReadOnlyList<PedidoParcela> parcelas)
    {
        if (parcelas.Count == 0)
        {
            return string.Empty;
        }

        var cultura = new CultureInfo("pt-BR");
        return string.Join(
            Environment.NewLine,
            parcelas.Select((parcela, index) =>
                $"{index + 1} - {parcela.Valor.ToString("C", cultura)} - {parcela.DataVencimento:dd/MM/yyyy}"));
    }
}
