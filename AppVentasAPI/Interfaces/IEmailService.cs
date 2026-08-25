using AppVentasAPI.Integrations.SAP.DTOs;
using AppVentasAPI.DTOs.Pedido.Request;
using AppVentasAPI.DTOs.Pedido.Response;
using AppVentasAPI.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AppVentasAPI.Interfaces
{
    public interface IEmailService
    {
        void EnviarCorreo(string to, string cc, string bcc, string asunto, string cuerpoHtml);

        // Sobrecarga heredada para los flujos que entregan las credenciales SMTP al generar el pedido.
        void EnviarCorreo(string to, string cc, string bcc, string asunto, string cuerpoHtml, string user, string password);

        void EnviarCorreoPdf(string to, string cc, string bcc, string asunto, string cuerpoHtml, byte[] pdfBytes, string fileName);
    }
}
