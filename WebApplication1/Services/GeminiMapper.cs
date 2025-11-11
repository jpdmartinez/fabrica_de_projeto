using WebApplication1.DTOs;
using WebApplication1.Interfaces;

namespace WebApplication1.Services
{
    public static class GeminiMapper
    {
        public static MultaData MapToMultaData(GeminiResponseDto geminiResponse)
        {
            if (geminiResponse == null)
                throw new ArgumentNullException(nameof(geminiResponse));

            var multaData = new MultaData();

            // Mapear cabeçalho
            if (geminiResponse.Cabecalho != null)
            {
                multaData.DataHora = ParseDateTime(geminiResponse.Cabecalho.DataHoraInfracao);
                multaData.Endereco = geminiResponse.Cabecalho.LocalInfracao;
                multaData.CodigoMulta = geminiResponse.Cabecalho.NumeroAit;
            }

            // Mapear dados do veículo
            if (geminiResponse.DadosVeiculo != null)
            {
                multaData.PlacaVeiculo = geminiResponse.DadosVeiculo.Placa;
                
                // Separar marca e modelo se estiverem juntos
                if (!string.IsNullOrEmpty(geminiResponse.DadosVeiculo.MarcaModelo))
                {
                    var partes = geminiResponse.DadosVeiculo.MarcaModelo.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                    multaData.MarcaVeiculo = partes.Length > 0 ? partes[0].Trim() : null;
                    multaData.ModeloVeiculo = partes.Length > 1 ? partes[1].Trim() : null;
                }
                
                multaData.TipoVeiculo = geminiResponse.DadosVeiculo.Categoria;
            }

            // Mapear dados do condutor
            if (geminiResponse.DadosCondutor != null)
            {
                multaData.NomeCondutor = geminiResponse.DadosCondutor.NomeCondutor;
                multaData.CNHCondutor = geminiResponse.DadosCondutor.NumeroCnhPgu;
                multaData.CPFCondutor = geminiResponse.DadosCondutor.CpfCondutor;
                multaData.CPF_UF = geminiResponse.DadosCondutor.UfCnh; // UF da CNH (pode ser usado como UF do CPF também)
            }

            // Mapear infração
            if (geminiResponse.Infracao != null)
            {
                multaData.Descricao = geminiResponse.Infracao.DescricaoInfracao;
                multaData.CodigoMulta = geminiResponse.Infracao.CodigoEnquadramento ?? multaData.CodigoMulta;
            }

            return multaData;
        }

        private static DateTime? ParseDateTime(string? dateTimeString)
        {
            if (string.IsNullOrWhiteSpace(dateTimeString))
                return null;

            // Tentar vários formatos de data/hora comuns
            var formats = new[]
            {
                "dd/MM/yyyy HH:mm",
                "dd/MM/yyyy HH:mm:ss",
                "yyyy-MM-dd HH:mm:ss",
                "yyyy-MM-ddTHH:mm:ss",
                "dd-MM-yyyy HH:mm",
                "dd/MM/yyyy"
            };

            foreach (var format in formats)
            {
                if (DateTime.TryParseExact(dateTimeString, format, null, System.Globalization.DateTimeStyles.None, out var result))
                    return result;
            }

            // Tentar parse genérico
            if (DateTime.TryParse(dateTimeString, out var parsedDate))
                return parsedDate;

            return null;
        }
    }
}

