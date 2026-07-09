using GeradorPromissoria.Models;

namespace GeradorPromissoria.Services;

public interface IPdfService
{
    void Gerar(PromissoriaModel promissoria, string caminhoArquivo);
    void Gerar(IReadOnlyList<PromissoriaModel> promissorias, string caminhoArquivo);
    void GerarRecibo(ReciboModel recibo, string caminhoArquivo);
    void GerarRecibos(IReadOnlyList<ReciboModel> recibos, string caminhoArquivo);
}
