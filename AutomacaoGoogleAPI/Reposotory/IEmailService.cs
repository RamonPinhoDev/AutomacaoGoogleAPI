
using System.Threading.Tasks;


namespace AutomacaoGoogleAPI.Reposotory;

public interface IEmailService
{
    Task SendEmailAsync(string emailDestinatario, string assunto, string mensagemTexto, string mensagemHtml);

    Task SendEmailAsyncBig(string emailDestinatario, string assunto, string mensagemTexto, string mensagemHtml);
    Task SendEmailAsyncEmpresasTechsSalvador(string emailDestinatario, string assunto, string mensagemTexto, string mensagemHtml);
    Task SendLinkeding(string emailDestinatario, string assunto, string mensagemTexto, string mensagemHtml);
    Task NaoEntregue(string emailDestinatario, string assunto, string mensagemTexto, string mensagemHtml);



}
