using WebApplication1.Interfaces;
using WebApplication1.DTOs;
using WebApplication1.Configuration;
using System.Text.Json;
using System.Text;

namespace WebApplication1.Services
{
    public class AIProcessingService : IAIProcessingService
    {
        private readonly ILogger<AIProcessingService> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly GeminiOptions _geminiOptions;

        public AIProcessingService(
            ILogger<AIProcessingService> logger,
            IHttpClientFactory httpClientFactory,
            Microsoft.Extensions.Options.IOptions<GeminiOptions> geminiOptions)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _geminiOptions = geminiOptions.Value;
        }

        public async Task<string> ProcessarImagemMultaAsync(byte[] imagemBytes)
        {
            try
            {
                _logger.LogInformation("Iniciando processamento de imagem de multa via Gemini API");

                if (string.IsNullOrEmpty(_geminiOptions.ApiKey))
                    throw new InvalidOperationException("Chave da API do Gemini não configurada");

                // Converter imagem para base64
                var base64Image = Convert.ToBase64String(imagemBytes);
                var mimeType = DetectMimeType(imagemBytes);

                // Criar o request para a API do Gemini
                var request = CreateGeminiRequest(base64Image, mimeType);

                // Fazer a chamada à API
                var url = $"{_geminiOptions.BaseUrl}/models/{_geminiOptions.Model}:generateContent?key={_geminiOptions.ApiKey}";
                
                var jsonRequest = JsonSerializer.Serialize(request, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                });

                using var httpClient = _httpClientFactory.CreateClient();
                httpClient.Timeout = TimeSpan.FromMinutes(5);
                
                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync(url, content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Erro na API do Gemini: {StatusCode} - {Error}", response.StatusCode, errorContent);
                    throw new HttpRequestException($"Erro ao chamar API do Gemini: {response.StatusCode} - {errorContent}");
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                var geminiResponse = JsonSerializer.Deserialize<GeminiApiResponseDto>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (geminiResponse?.Candidates == null || geminiResponse.Candidates.Count == 0)
                    throw new InvalidOperationException("Resposta da API do Gemini está vazia");

                var textResponse = geminiResponse.Candidates[0]?.Content?.Parts?.FirstOrDefault()?.Text;
                if (string.IsNullOrEmpty(textResponse))
                    throw new InvalidOperationException("Resposta da API do Gemini não contém texto");

                _logger.LogInformation("Processamento de imagem concluído com sucesso");
                return textResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar imagem de multa");
                throw;
            }
        }

        public async Task<MultaData> ExtrairDadosMultaAsync(string jsonData)
        {
            try
            {
                _logger.LogInformation("Iniciando extração de dados da multa");

                // Deserializar resposta do Gemini
                var geminiResponse = JsonSerializer.Deserialize<GeminiResponseDto>(jsonData, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (geminiResponse == null)
                    throw new InvalidOperationException("Falha ao deserializar resposta do Gemini");

                // Mapear para MultaData
                var dadosMulta = GeminiMapper.MapToMultaData(geminiResponse);

                // Validar dados extraídos
                await ValidarDadosMultaAsync(dadosMulta);

                _logger.LogInformation("Extração de dados concluída com sucesso");
                return dadosMulta;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao extrair dados da multa");
                throw;
            }
        }

        public async Task<bool> ValidarDadosMultaAsync(MultaData dados)
        {
            try
            {
                _logger.LogInformation("Iniciando validação dos dados da multa");

                var erros = new List<string>();

                // Validar placa
                if (string.IsNullOrEmpty(dados.PlacaVeiculo))
                    erros.Add("Placa do veículo é obrigatória");
                else if (!ValidarPlaca(dados.PlacaVeiculo))
                    erros.Add("Formato de placa inválido");

                // Validar CPF do condutor
                if (string.IsNullOrEmpty(dados.CPFCondutor))
                    erros.Add("CPF do condutor é obrigatório");
                else if (!ValidarCPF(dados.CPFCondutor))
                    erros.Add("CPF do condutor inválido");

                // Validar CNH
                if (string.IsNullOrEmpty(dados.CNHCondutor))
                    erros.Add("CNH do condutor é obrigatória");

                // Validar nome do condutor
                if (string.IsNullOrEmpty(dados.NomeCondutor))
                    erros.Add("Nome do condutor é obrigatório");

                // Validar código da multa
                if (string.IsNullOrEmpty(dados.CodigoMulta))
                    erros.Add("Código da multa é obrigatório");

                // Validar data/hora
                if (!dados.DataHora.HasValue)
                    erros.Add("Data e hora são obrigatórias");
                else if (dados.DataHora.Value > DateTime.Now)
                    erros.Add("Data e hora não podem ser futuras");

                // Validar endereço
                if (string.IsNullOrEmpty(dados.Endereco))
                    erros.Add("Endereço é obrigatório");

                // Validar descrição
                if (string.IsNullOrEmpty(dados.Descricao))
                    erros.Add("Descrição da multa é obrigatória");

                if (erros.Any())
                {
                    var mensagemErro = string.Join("; ", erros);
                    _logger.LogWarning("Dados da multa inválidos: {Erros}", mensagemErro);
                    throw new InvalidOperationException($"Dados inválidos: {mensagemErro}");
                }

                _logger.LogInformation("Validação dos dados concluída com sucesso");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao validar dados da multa");
                throw;
            }
        }

        public async Task<string> ConverterParaJsonAsync(MultaData dados)
        {
            try
            {
                _logger.LogInformation("Convertendo dados para JSON");

                var opcoes = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                var json = JsonSerializer.Serialize(dados, opcoes);
                
                _logger.LogInformation("Conversão para JSON concluída com sucesso");
                return json;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao converter dados para JSON");
                throw;
            }
        }

        private bool ValidarPlaca(string placa)
        {
            if (string.IsNullOrEmpty(placa))
                return false;

            placa = placa.Replace(" ", "").ToUpper();

            // Validação para placas antigas (ABC-1234) ou Mercosul (ABC1D23)
            if (placa.Length == 7)
            {
                // Placa Mercosul: ABC1D23
                if (char.IsLetter(placa[0]) && char.IsLetter(placa[1]) && char.IsLetter(placa[2]) &&
                    char.IsDigit(placa[3]) && char.IsLetter(placa[4]) && char.IsDigit(placa[5]) && char.IsDigit(placa[6]))
                {
                    return true;
                }

                // Placa antiga: ABC1234
                if (char.IsLetter(placa[0]) && char.IsLetter(placa[1]) && char.IsLetter(placa[2]) &&
                    char.IsDigit(placa[3]) && char.IsDigit(placa[4]) && char.IsDigit(placa[5]) && char.IsDigit(placa[6]))
                {
                    return true;
                }
            }

            // Placa com hífen: ABC-1234
            if (placa.Length == 8 && placa[3] == '-')
            {
                var partes = placa.Split('-');
                if (partes.Length == 2 && partes[0].Length == 3 && partes[1].Length == 4)
                {
                    return char.IsLetter(partes[0][0]) && char.IsLetter(partes[0][1]) && char.IsLetter(partes[0][2]) &&
                           char.IsDigit(partes[1][0]) && char.IsDigit(partes[1][1]) && char.IsDigit(partes[1][2]) && char.IsDigit(partes[1][3]);
                }
            }

            return false;
        }

        private bool ValidarCPF(string cpf)
        {
            if (string.IsNullOrEmpty(cpf))
                return false;

            cpf = cpf.Replace(".", "").Replace("-", "").Replace(" ", "");

            if (cpf.Length != 11)
                return false;

            if (cpf.All(c => c == cpf[0]))
                return false;

            int[] multiplicador1 = { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] multiplicador2 = { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

            string tempCpf = cpf.Substring(0, 9);
            int soma = 0;

            for (int i = 0; i < 9; i++)
                soma += int.Parse(tempCpf[i].ToString()) * multiplicador1[i];

            int resto = soma % 11;
            if (resto < 2)
                resto = 0;
            else
                resto = 11 - resto;

            string digito = resto.ToString();
            tempCpf = tempCpf + digito;
            soma = 0;

            for (int i = 0; i < 10; i++)
                soma += int.Parse(tempCpf[i].ToString()) * multiplicador2[i];

            resto = soma % 11;
            if (resto < 2)
                resto = 0;
            else
                resto = 11 - resto;

            digito = digito + resto.ToString();

            return cpf.EndsWith(digito);
        }

        private object CreateGeminiRequest(string base64Image, string mimeType)
        {
            var systemInstruction = @"Você é um Agente de Digitalização e Extração de Dados altamente preciso, especializado na leitura e processamento de Talonários Manuais de Infrações de Trânsito.

Sua tarefa é analisar a imagem de um talonário (Auto de Infração de Trânsito - AIT), identificar todos os campos e dados manuscritos ou impressos relevantes, e retornar o resultado em um objeto JSON estritamente formatado.

Atenção: Mantenha a fidelidade aos dados. Se um campo estiver ilegível, vazio ou ausente na imagem, atribua o valor null ou uma string vazia ("""") a essa chave no JSON, mas nunca omita a chave.";

            var request = new
            {
                contents = new[]
                {
                    new
                    {
                        role = "user",
                        parts = new[]
                        {
                            new
                            {
                                inlineData = new
                                {
                                    mimeType = mimeType,
                                    data = base64Image
                                }
                            }
                        }
                    }
                },
                generationConfig = new
                {
                    temperature = 0,
                    responseMimeType = "application/json",
                    responseSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            cabecalho = new
                            {
                                type = "object",
                                properties = new
                                {
                                    orgao_autuador = new { type = "string" },
                                    numero_ait = new { type = "string" },
                                    data_hora_infracao = new { type = "string" },
                                    local_infracao = new { type = "string" }
                                }
                            },
                            dados_veiculo = new
                            {
                                type = "object",
                                properties = new
                                {
                                    placa = new { type = "string" },
                                    uf_placa = new { type = "string" },
                                    marca_modelo = new { type = "string" },
                                    cor = new { type = "string" },
                                    categoria = new { type = "string" },
                                    chassi = new { type = "string" }
                                }
                            },
                            dados_condutor = new
                            {
                                type = "object",
                                properties = new
                                {
                                    nome_condutor = new { type = "string" },
                                    numero_cnh_pgu = new { type = "string" },
                                    uf_cnh = new { type = "string" },
                                    cpf_condutor = new { type = "string" },
                                    abordagem = new { type = "string" }
                                }
                            },
                            infracao = new
                            {
                                type = "object",
                                properties = new
                                {
                                    codigo_enquadramento = new { type = "string" },
                                    descricao_infracao = new { type = "string" },
                                    amparo_legal = new { type = "string" },
                                    medida_administrativa = new { type = "string" },
                                    obs_agente = new { type = "string" }
                                }
                            },
                            dados_agente = new
                            {
                                type = "object",
                                properties = new
                                {
                                    matricula_agente = new { type = "string" },
                                    nome_agente = new { type = "string" },
                                    assinatura_presente = new { type = "boolean" }
                                }
                            },
                            assinatura_recebedor = new
                            {
                                type = "object",
                                properties = new
                                {
                                    nome_recebedor = new { type = "string" },
                                    doc_recebedor = new { type = "string" },
                                    assinatura_presente = new { type = "boolean" }
                                }
                            }
                        },
                        required = new[] { "cabecalho", "dados_veiculo", "dados_condutor", "infracao", "dados_agente", "assinatura_recebedor" }
                    }
                },
                systemInstruction = new
                {
                    parts = new[]
                    {
                        new
                        {
                            text = systemInstruction
                        }
                    }
                }
            };

            return request;
        }

        private string DetectMimeType(byte[] imageBytes)
        {
            // Detectar MIME type baseado nos primeiros bytes (magic numbers)
            if (imageBytes.Length < 4)
                return "image/jpeg"; // Default

            // JPEG: FF D8 FF
            if (imageBytes[0] == 0xFF && imageBytes[1] == 0xD8 && imageBytes[2] == 0xFF)
                return "image/jpeg";

            // PNG: 89 50 4E 47
            if (imageBytes[0] == 0x89 && imageBytes[1] == 0x50 && imageBytes[2] == 0x4E && imageBytes[3] == 0x47)
                return "image/png";

            // GIF: 47 49 46 38
            if (imageBytes[0] == 0x47 && imageBytes[1] == 0x49 && imageBytes[2] == 0x46 && imageBytes[3] == 0x38)
                return "image/gif";

            // WebP: RIFF...WEBP
            if (imageBytes.Length >= 12 &&
                imageBytes[0] == 0x52 && imageBytes[1] == 0x49 && imageBytes[2] == 0x46 && imageBytes[3] == 0x46 &&
                imageBytes[8] == 0x57 && imageBytes[9] == 0x45 && imageBytes[10] == 0x42 && imageBytes[11] == 0x50)
                return "image/webp";

            return "image/jpeg"; // Default
        }
    }
}
