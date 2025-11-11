using System.Text.Json.Serialization;

namespace WebApplication1.DTOs
{
    public class GeminiResponseDto
    {
        [JsonPropertyName("cabecalho")]
        public CabecalhoDto? Cabecalho { get; set; }

        [JsonPropertyName("dados_veiculo")]
        public DadosVeiculoDto? DadosVeiculo { get; set; }

        [JsonPropertyName("dados_condutor")]
        public DadosCondutorDto? DadosCondutor { get; set; }

        [JsonPropertyName("infracao")]
        public InfracaoDto? Infracao { get; set; }

        [JsonPropertyName("dados_agente")]
        public DadosAgenteDto? DadosAgente { get; set; }

        [JsonPropertyName("assinatura_recebedor")]
        public AssinaturaRecebedorDto? AssinaturaRecebedor { get; set; }
    }

    public class CabecalhoDto
    {
        [JsonPropertyName("orgao_autuador")]
        public string? OrgaoAutuador { get; set; }

        [JsonPropertyName("numero_ait")]
        public string? NumeroAit { get; set; }

        [JsonPropertyName("data_hora_infracao")]
        public string? DataHoraInfracao { get; set; }

        [JsonPropertyName("local_infracao")]
        public string? LocalInfracao { get; set; }
    }

    public class DadosVeiculoDto
    {
        [JsonPropertyName("placa")]
        public string? Placa { get; set; }

        [JsonPropertyName("uf_placa")]
        public string? UfPlaca { get; set; }

        [JsonPropertyName("marca_modelo")]
        public string? MarcaModelo { get; set; }

        [JsonPropertyName("cor")]
        public string? Cor { get; set; }

        [JsonPropertyName("categoria")]
        public string? Categoria { get; set; }

        [JsonPropertyName("chassi")]
        public string? Chassi { get; set; }
    }

    public class DadosCondutorDto
    {
        [JsonPropertyName("nome_condutor")]
        public string? NomeCondutor { get; set; }

        [JsonPropertyName("numero_cnh_pgu")]
        public string? NumeroCnhPgu { get; set; }

        [JsonPropertyName("uf_cnh")]
        public string? UfCnh { get; set; }

        [JsonPropertyName("cpf_condutor")]
        public string? CpfCondutor { get; set; }

        [JsonPropertyName("abordagem")]
        public string? Abordagem { get; set; }
    }

    public class InfracaoDto
    {
        [JsonPropertyName("codigo_enquadramento")]
        public string? CodigoEnquadramento { get; set; }

        [JsonPropertyName("descricao_infracao")]
        public string? DescricaoInfracao { get; set; }

        [JsonPropertyName("amparo_legal")]
        public string? AmparoLegal { get; set; }

        [JsonPropertyName("medida_administrativa")]
        public string? MedidaAdministrativa { get; set; }

        [JsonPropertyName("obs_agente")]
        public string? ObsAgente { get; set; }
    }

    public class DadosAgenteDto
    {
        [JsonPropertyName("matricula_agente")]
        public string? MatriculaAgente { get; set; }

        [JsonPropertyName("nome_agente")]
        public string? NomeAgente { get; set; }

        [JsonPropertyName("assinatura_presente")]
        public bool? AssinaturaPresente { get; set; }
    }

    public class AssinaturaRecebedorDto
    {
        [JsonPropertyName("nome_recebedor")]
        public string? NomeRecebedor { get; set; }

        [JsonPropertyName("doc_recebedor")]
        public string? DocRecebedor { get; set; }

        [JsonPropertyName("assinatura_presente")]
        public bool? AssinaturaPresente { get; set; }
    }
}

