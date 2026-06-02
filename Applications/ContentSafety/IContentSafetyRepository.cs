namespace VHBurguer.Applications.ContentSafety
{
    public interface IContentSafetyRepository
    {
        //aprovado -> texto foi aprovado ou nao
        //msg -> aviso da recusa do texto
        Task<(bool aprovado, string msg)> ValidarConteudo(string texto);
    }
}
