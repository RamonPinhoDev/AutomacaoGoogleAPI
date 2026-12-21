using AutomacaoGoogleAPI.Data;
using ClinicaEscolaUninassau.Settings;
using MailKit.Net.Smtp;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MimeKit;
using System;
using System.Text;
using System.Threading.Tasks;

namespace AutomacaoGoogleAPI.Reposotory
{
    public class GMailService : IEmailService
    {
        private readonly AppDbContext _context;

        public GMailService(AppDbContext context)
        {
            _context = context;
        }

       
        public async Task SendEmailAsync(string emailDestinatario, string assunto, string mensagemTexto, string mensagemHtml)
        {
            emailDestinatario = "vagas@atrativarh.com.br";
             var empresa = await _context.Empresas.Where(e => e.Enviado == false).ToListAsync();
            
            

                foreach (var emp in empresa)
                {

                var mensage = new StringBuilder();

                mensage.Append($"<p>Olá, equipe da {emp.NomeDaEmpresa}.</p>");

                mensage.Append("<p>Meu nome é Ramon Moreira Pinho, sou graduado em Sistemas de Informação e atualmente estou cursando Pós-Graduação em Engenharia de Software, com foco em tecnologias .NET.</p>");

                mensage.Append("<p>Atuo no desenvolvimento de aplicações utilizando C#, .NET, ASP.NET Core, APIs REST, SQL e Angular, além de possuir experiência com arquitetura de software, microsserviços e desenvolvimento de soluções envolvendo agentes de Inteligência Artificial e RAG.</p>");

                mensage.Append("<p>Gostaria de compartilhar também meu portfólio, onde apresento projetos e soluções desenvolvidas envolvendo agentes de Inteligência Artificial e RAG:</p>");

                mensage.Append("<p>Portfólio: <a href='https://smartnewai.com'>https://smartnewai.com</a></p>");

                mensage.Append("<p>Apresentação do projeto SmartNewAI: <a href='https://www.youtube.com/watch?v=1bN_Nuh-x-k'>https://www.youtube.com/watch?v=1bN_Nuh-x-k</a></p>");

                mensage.Append("<p>Encaminho meu currículo para avaliação e fico à disposição para participar de processos seletivos que estejam alinhados ao meu perfil.</p>");

                mensage.Append("<p>Obrigado pela atenção.</p>");

                mensage.Append("<p>Atenciosamente,<br><br>");
                mensage.Append("Ramon Moreira Pinho<br>");
                mensage.Append("Desenvolvedor C#/.NET<br>");
                mensage.Append("Tel: 71981915460<br>");
                mensage.Append("LinkedIn: <a href='https://www.linkedin.com/in/ramon-pinho-414b973b4/'>https://www.linkedin.com/in/ramon-pinho-414b973b4/</a><br>");
                mensage.Append("</p>");






                var mensagem = new MimeMessage();
                mensagem.From.Add(new MailboxAddress("ramonmpinho@gmail.com", "ramonmpinho@gmail.com"));
                mensagem.To.Add(MailboxAddress.Parse(emp.EmailDaEmpresa));
                mensagem.Subject = "Desenvolvedor C#/.NET | Candidatura – Ramon Moreira Pinho";
                var builder = new BodyBuilder { TextBody = "", HtmlBody = mensage.ToString() };
                builder.Attachments.Add("C:\\Users\\ramon\\Documents\\emails\\Ramon_pinho_cv.pdf");
                mensagem.Body = builder.ToMessageBody();
                try
                {
                    var smtpClient = new SmtpClient();
                    smtpClient.ServerCertificateValidationCallback = (s, c, h, e) => true;
                    await smtpClient.ConnectAsync("smtp.gmail.com", 465).ConfigureAwait(false);
                    await smtpClient.AuthenticateAsync("ramonmpinho@gmail.com", "pkcexkltsrepteyj").ConfigureAwait(false);
                    await smtpClient.SendAsync(mensagem).ConfigureAwait(false);
                    await smtpClient.DisconnectAsync(true).ConfigureAwait(false);



                    var envio = await _context.Empresas.FirstOrDefaultAsync(c => c.EmpresasId == emp.EmpresasId);
                    envio.Enviado = true;

                    _context.Empresas.Update(envio);

                    await _context.SaveChangesAsync();


                }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException(ex.Message);
                    }

                }

            
        }

        public async Task SendEmailAsyncBig(string emailDestinatario, string assunto, string mensagemTexto, string mensagemHtml)
        {


            var empresa = await _context.BigsTechs.Where(e => e.Enviado == false).ToListAsync();



            foreach (var emp in empresa)
            {

                var mensage = new StringBuilder();

                mensage.Append($"<p>Olá, equipe da {emp.NomeDaEmpresa}.</p>");

                mensage.Append("<p>Meu nome é Ramon Moreira Pinho, sou graduado em Sistemas de Informação e atualmente estou cursando Pós-Graduação em Engenharia de Software, com foco em tecnologias .NET.</p>");

                mensage.Append("<p>Atuo no desenvolvimento de aplicações utilizando C#, .NET, ASP.NET Core, APIs REST, SQL e Angular, além de possuir experiência com arquitetura de software, microsserviços e desenvolvimento de soluções envolvendo agentes de Inteligência Artificial e RAG.</p>");

                mensage.Append("<p>Gostaria de compartilhar também meu portfólio, onde apresento projetos e soluções desenvolvidas envolvendo agentes de Inteligência Artificial e RAG:</p>");

                mensage.Append("<p>Portfólio: <a href='https://smartnewai.com'>https://smartnewai.com</a></p>");

                mensage.Append("<p>Apresentação do projeto SmartNewAI: <a href='https://www.youtube.com/watch?v=1bN_Nuh-x-k'>https://www.youtube.com/watch?v=1bN_Nuh-x-k</a></p>");

                mensage.Append("<p>Encaminho meu currículo para avaliação e fico à disposição para participar de processos seletivos que estejam alinhados ao meu perfil.</p>");

                mensage.Append("<p>Obrigado pela atenção.</p>");

                mensage.Append("<p>Atenciosamente,<br><br>");
                mensage.Append("Ramon Moreira Pinho<br>");
                mensage.Append("Desenvolvedor C#/.NET<br>");
                mensage.Append("Tel: 71981915460<br>");
                mensage.Append("LinkedIn: <a href='https://www.linkedin.com/in/ramon-pinho-414b973b4/'>https://www.linkedin.com/in/ramon-pinho-414b973b4/</a><br>");
                mensage.Append("</p>");






                var mensagem = new MimeMessage();
                mensagem.From.Add(new MailboxAddress("ramonmpinho@gmail.com", "ramonmpinho@gmail.com"));
                mensagem.To.Add(MailboxAddress.Parse(emp.EmailDaEmpresa));
                mensagem.Subject = "Desenvolvedor C#/.NET | Candidatura – Ramon Moreira Pinho";
                var builder = new BodyBuilder { TextBody = "", HtmlBody = mensage.ToString() };
                builder.Attachments.Add("C:\\Users\\ramon\\Documents\\emails\\Ramon_pinho_cv.pdf");
                mensagem.Body = builder.ToMessageBody();
                try
                {
                    var smtpClient = new SmtpClient();
                    smtpClient.ServerCertificateValidationCallback = (s, c, h, e) => true;
                    await smtpClient.ConnectAsync("smtp.gmail.com", 465).ConfigureAwait(false);
                    await smtpClient.AuthenticateAsync("ramonmpinho@gmail.com", "pkcexkltsrepteyj").ConfigureAwait(false);
                    await smtpClient.SendAsync(mensagem).ConfigureAwait(false);
                    await smtpClient.DisconnectAsync(true).ConfigureAwait(false);



                    var envio = await _context.BigsTechs.FirstOrDefaultAsync(c => c.EmpresasId == emp.EmpresasId);
                    envio.Enviado = true;

                    _context.BigsTechs.Update(envio);

                    await _context.SaveChangesAsync();


                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(ex.Message);
                }

            }
        }

        public async Task SendEmailAsyncEmpresasTechsSalvador(string emailDestinatario, string assunto, string mensagemTexto, string mensagemHtml)
        {
            var empresa = await _context.EmpresasTechsSalvador.Where(e => e.Enviado == false).ToListAsync();



            foreach (var emp in empresa)
            {

                var mensage = new StringBuilder();

                mensage.Append($"<p>Olá, equipe da {emp.NomeDaEmpresa}.</p>");

                mensage.Append("<p>Meu nome é Ramon Moreira Pinho, sou graduado em Sistemas de Informação e atualmente estou cursando Pós-Graduação em Engenharia de Software, com foco em tecnologias .NET.</p>");

                mensage.Append("<p>Atuo no desenvolvimento de aplicações utilizando C#, .NET, ASP.NET Core, APIs REST, SQL e Angular, além de possuir experiência com arquitetura de software, microsserviços e desenvolvimento de soluções envolvendo agentes de Inteligência Artificial e RAG.</p>");

                mensage.Append("<p>Gostaria de compartilhar também meu portfólio, onde apresento projetos e soluções desenvolvidas envolvendo agentes de Inteligência Artificial e RAG:</p>");

                mensage.Append("<p>Portfólio: <a href='https://smartnewai.com'>https://smartnewai.com</a></p>");

                mensage.Append("<p>Apresentação do projeto SmartNewAI: <a href='https://www.youtube.com/watch?v=1bN_Nuh-x-k'>https://www.youtube.com/watch?v=1bN_Nuh-x-k</a></p>");

                mensage.Append("<p>Encaminho meu currículo para avaliação e fico à disposição para participar de processos seletivos que estejam alinhados ao meu perfil.</p>");

                mensage.Append("<p>Obrigado pela atenção.</p>");

                mensage.Append("<p>Atenciosamente,<br><br>");
                mensage.Append("Ramon Moreira Pinho<br>");
                mensage.Append("Desenvolvedor C#/.NET<br>");
                mensage.Append("Tel: 71981915460<br>");
                mensage.Append("LinkedIn: <a href='https://www.linkedin.com/in/ramon-pinho-414b973b4/'>https://www.linkedin.com/in/ramon-pinho-414b973b4/</a><br>");
                mensage.Append("</p>");






                var mensagem = new MimeMessage();
                mensagem.From.Add(new MailboxAddress("ramonmpinho@gmail.com", "ramonmpinho@gmail.com"));
                mensagem.To.Add(MailboxAddress.Parse(emp.EmailDaEmpresa));
                mensagem.Subject = "Desenvolvedor C#/.NET | Candidatura – Ramon Moreira Pinho";
                var builder = new BodyBuilder { TextBody = "", HtmlBody = mensage.ToString() };
                builder.Attachments.Add("C:\\Users\\ramon\\Documents\\emails\\Ramon_pinho_cv.pdf");
                mensagem.Body = builder.ToMessageBody();
                try
                {
                    var smtpClient = new SmtpClient();
                    smtpClient.ServerCertificateValidationCallback = (s, c, h, e) => true;
                    await smtpClient.ConnectAsync("smtp.gmail.com", 465).ConfigureAwait(false);
                    await smtpClient.AuthenticateAsync("ramonmpinho@gmail.com", "pkcexkltsrepteyj").ConfigureAwait(false);
                    await smtpClient.SendAsync(mensagem).ConfigureAwait(false);
                    await smtpClient.DisconnectAsync(true).ConfigureAwait(false);



                    var envio = await _context.EmpresasTechsSalvador.FirstOrDefaultAsync(c => c.EmpresasId == emp.EmpresasId);
                    envio.Enviado = true;

                    _context.EmpresasTechsSalvador.Update(envio);

                    await _context.SaveChangesAsync();


                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(ex.Message);
                }

            }
        }

        public async Task SendLinkeding(string emailDestinatario, string assunto, string mensagemTexto, string mensagemHtml)
        {
            var empresa = await _context.TecRecruteLinkedin.Where(e => e.Enviado == false).ToListAsync();



            foreach (var emp in empresa)
            {

                var mensage = new StringBuilder();

                mensage.Append($"<p>Olá, {emp.NomeRecruter}.</p>");

                mensage.Append("<p>Meu nome é Ramon Moreira Pinho, sou graduado em Sistemas de Informação e atualmente estou cursando Pós-Graduação em Engenharia de Software, com foco em tecnologias .NET.</p>");

                mensage.Append("<p>Atuo no desenvolvimento de aplicações utilizando C#, .NET, ASP.NET Core, APIs REST, SQL e Angular, além de possuir experiência com arquitetura de software, microsserviços e desenvolvimento de soluções envolvendo agentes de Inteligência Artificial e RAG.</p>");

                mensage.Append("<p>Gostaria de compartilhar também meu portfólio, onde apresento projetos e soluções desenvolvidas envolvendo agentes de Inteligência Artificial e RAG:</p>");

                mensage.Append("<p>Portfólio: <a href='https://smartnewai.com'>https://smartnewai.com</a></p>");

                mensage.Append("<p>Apresentação do projeto SmartNewAI: <a href='https://www.youtube.com/watch?v=1bN_Nuh-x-k'>https://www.youtube.com/watch?v=1bN_Nuh-x-k</a></p>");

                mensage.Append("<p>Encaminho meu currículo para avaliação e fico à disposição para participar de processos seletivos que estejam alinhados ao meu perfil.</p>");

                mensage.Append("<p>Obrigado pela atenção.</p>");

                mensage.Append("<p>Atenciosamente,<br><br>");
                mensage.Append("Ramon Moreira Pinho<br>");
                mensage.Append("Desenvolvedor C#/.NET<br>");
                mensage.Append("Tel: 71981915460<br>");
                mensage.Append("LinkedIn: <a href='https://www.linkedin.com/in/ramon-pinho-414b973b4/'>https://www.linkedin.com/in/ramon-pinho-414b973b4/</a><br>");
                mensage.Append("</p>");






                var mensagem = new MimeMessage();
                mensagem.From.Add(new MailboxAddress("ramonmpinho@gmail.com", "ramonmpinho@gmail.com"));
                mensagem.To.Add(MailboxAddress.Parse(emp.Email));
                mensagem.Subject = "Desenvolvedor C#/.NET | Candidatura – Ramon Moreira Pinho";
                var builder = new BodyBuilder { TextBody = "", HtmlBody = mensage.ToString() };
                builder.Attachments.Add("C:\\Users\\ramon\\Documents\\emails\\Ramon_pinho_cv.pdf");

                mensagem.Body = builder.ToMessageBody();
                try
                {
                    var smtpClient = new SmtpClient();
                    smtpClient.ServerCertificateValidationCallback = (s, c, h, e) => true;
                    await smtpClient.ConnectAsync("smtp.gmail.com", 465).ConfigureAwait(false);
                    await smtpClient.AuthenticateAsync("ramonmpinho@gmail.com", "pkcexkltsrepteyj").ConfigureAwait(false);
                    await smtpClient.SendAsync(mensagem).ConfigureAwait(false);
                    await smtpClient.DisconnectAsync(true).ConfigureAwait(false);



                    var envio = await _context.TecRecruteLinkedin.FirstOrDefaultAsync(c => c.TecRecruteLinkedinId == emp.TecRecruteLinkedinId);
                    envio.Enviado = true;

                    _context.TecRecruteLinkedin.Update(envio);

                    await _context.SaveChangesAsync();


                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(ex.Message);
                }

            }

        }
             public async Task NaoEntregue(string emailDestinatario, string assunto, string mensagemTexto, string mensagemHtml)
        {
            var empresa = await _context.NaoEntregue.Where(e => e.Enviado == true).ToListAsync();



            foreach (var emp in empresa)
            {

                var mensage = new StringBuilder();

                mensage.Append($"<p>Olá, {emp.NomeRecruter}.</p>");

                mensage.Append("<p>Meu nome é Ramon Moreira Pinho, sou graduado em Sistemas de Informação e atualmente estou cursando Pós-Graduação em Engenharia de Software, com foco em tecnologias .NET.</p>");

                mensage.Append("<p>Atuo no desenvolvimento de aplicações utilizando C#, .NET, ASP.NET Core, APIs REST, SQL e Angular, além de possuir experiência com arquitetura de software, microsserviços e desenvolvimento de soluções envolvendo agentes de Inteligência Artificial e RAG.</p>");

                mensage.Append("<p>Gostaria de compartilhar também meu portfólio, onde apresento projetos e soluções desenvolvidas envolvendo agentes de Inteligência Artificial e RAG:</p>");

                mensage.Append("<p>Portfólio: <a href='https://smartnewai.com'>https://smartnewai.com</a></p>");

                mensage.Append("<p>Apresentação do projeto SmartNewAI: <a href='https://www.youtube.com/watch?v=1bN_Nuh-x-k'>https://www.youtube.com/watch?v=1bN_Nuh-x-k</a></p>");

                mensage.Append("<p>Encaminho meu currículo para avaliação e fico à disposição para participar de processos seletivos que estejam alinhados ao meu perfil.</p>");

                mensage.Append("<p>Obrigado pela atenção.</p>");

                mensage.Append("<p>Atenciosamente,<br><br>");
                mensage.Append("Ramon Moreira Pinho<br>");
                mensage.Append("Desenvolvedor C#/.NET<br>");
                mensage.Append("Tel: 71981915460<br>");
                mensage.Append("LinkedIn: <a href='https://www.linkedin.com/in/ramon-pinho-414b973b4/'>https://www.linkedin.com/in/ramon-pinho-414b973b4/</a><br>");
                mensage.Append("</p>");






                var mensagem = new MimeMessage();
                mensagem.From.Add(new MailboxAddress("ramonmpinho@gmail.com", "ramonmpinho@gmail.com"));
                mensagem.To.Add(MailboxAddress.Parse(emp.Email));
                mensagem.Subject = "Desenvolvedor C#/.NET | Candidatura – Ramon Moreira Pinho";
                var builder = new BodyBuilder { TextBody = "", HtmlBody = mensage.ToString() };
                builder.Attachments.Add("C:\\Users\\ramon\\Documents\\emails\\Ramon_pinho_cv.pdf");

                mensagem.Body = builder.ToMessageBody();
                try
                {
                    var smtpClient = new SmtpClient();
                    smtpClient.ServerCertificateValidationCallback = (s, c, h, e) => true;
                    await smtpClient.ConnectAsync("smtp.gmail.com", 465).ConfigureAwait(false);
                    await smtpClient.AuthenticateAsync("ramonmpinho@gmail.com", "pkcexkltsrepteyj").ConfigureAwait(false);
                    await smtpClient.SendAsync(mensagem).ConfigureAwait(false);
                    await smtpClient.DisconnectAsync(true).ConfigureAwait(false);



                    var envio = await _context.NaoEntregue.FirstOrDefaultAsync(c => c.NaoEntregueId == emp.NaoEntregueId);
                    envio.Enviado = false;

                    _context.NaoEntregue.Update(envio);

                    await _context.SaveChangesAsync();


                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(ex.Message);
                }

            }

        }
    }
    }
