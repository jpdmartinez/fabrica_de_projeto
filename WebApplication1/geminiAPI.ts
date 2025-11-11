/**
 * Exemplo de integração com a API do Gemini usando TypeScript
 * 
 * Para executar este código, você precisa instalar as dependências:
 * npm install node-fetch @types/node
 * 
 * Ou usar a API REST diretamente com fetch nativo (Node.js 18+)
 * 
 * Configure a variável de ambiente GEMINI_API_KEY com sua chave da API
 */

import * as fs from 'fs';
import * as path from 'path';

interface GeminiResponse {
  cabecalho: {
    orgao_autuador?: string;
    numero_ait?: string;
    data_hora_infracao?: string;
    local_infracao?: string;
  };
  dados_veiculo: {
    placa?: string;
    uf_placa?: string;
    marca_modelo?: string;
    cor?: string;
    categoria?: string;
    chassi?: string;
  };
  dados_condutor: {
    nome_condutor?: string;
    numero_cnh_pgu?: string;
    uf_cnh?: string;
    cpf_condutor?: string;
    abordagem?: string;
  };
  infracao: {
    codigo_enquadramento?: string;
    descricao_infracao?: string;
    amparo_legal?: string;
    medida_administrativa?: string;
    obs_agente?: string;
  };
  dados_agente: {
    matricula_agente?: string;
    nome_agente?: string;
    assinatura_presente?: boolean;
  };
  assinatura_recebedor: {
    nome_recebedor?: string;
    doc_recebedor?: string;
    assinatura_presente?: boolean;
  };
}

async function processarImagemMulta(
  imagemPath: string,
  apiKey: string,
  model: string = 'gemini-2.0-flash-exp'
): Promise<GeminiResponse> {
  const baseUrl = 'https://generativelanguage.googleapis.com/v1beta';
  const url = `${baseUrl}/models/${model}:generateContent?key=${apiKey}`;

  // Ler a imagem e converter para base64
  const imageBuffer = fs.readFileSync(imagemPath);
  const base64Image = imageBuffer.toString('base64');
  
  // Detectar MIME type baseado na extensão
  const ext = path.extname(imagemPath).toLowerCase();
  const mimeType = ext === '.png' ? 'image/png' : 
                   ext === '.gif' ? 'image/gif' : 
                   ext === '.webp' ? 'image/webp' : 'image/jpeg';

  const systemInstruction = `Você é um Agente de Digitalização e Extração de Dados altamente preciso, especializado na leitura e processamento de Talonários Manuais de Infrações de Trânsito.

Sua tarefa é analisar a imagem de um talonário (Auto de Infração de Trânsito - AIT), identificar todos os campos e dados manuscritos ou impressos relevantes, e retornar o resultado em um objeto JSON estritamente formatado.

Atenção: Mantenha a fidelidade aos dados. Se um campo estiver ilegível, vazio ou ausente na imagem, atribua o valor null ou uma string vazia ("") a essa chave no JSON, mas nunca omita a chave.`;

  const requestBody = {
    contents: [
      {
        role: 'user',
        parts: [
          {
            inlineData: {
              mimeType: mimeType,
              data: base64Image
            }
          }
        ]
      }
    ],
    generationConfig: {
      temperature: 0,
      responseMimeType: 'application/json',
      responseSchema: {
        type: 'object',
        properties: {
          cabecalho: {
            type: 'object',
            properties: {
              orgao_autuador: { type: 'string' },
              numero_ait: { type: 'string' },
              data_hora_infracao: { type: 'string' },
              local_infracao: { type: 'string' }
            }
          },
          dados_veiculo: {
            type: 'object',
            properties: {
              placa: { type: 'string' },
              uf_placa: { type: 'string' },
              marca_modelo: { type: 'string' },
              cor: { type: 'string' },
              categoria: { type: 'string' },
              chassi: { type: 'string' }
            }
          },
          dados_condutor: {
            type: 'object',
            properties: {
              nome_condutor: { type: 'string' },
              numero_cnh_pgu: { type: 'string' },
              uf_cnh: { type: 'string' },
              cpf_condutor: { type: 'string' },
              abordagem: { type: 'string' }
            }
          },
          infracao: {
            type: 'object',
            properties: {
              codigo_enquadramento: { type: 'string' },
              descricao_infracao: { type: 'string' },
              amparo_legal: { type: 'string' },
              medida_administrativa: { type: 'string' },
              obs_agente: { type: 'string' }
            }
          },
          dados_agente: {
            type: 'object',
            properties: {
              matricula_agente: { type: 'string' },
              nome_agente: { type: 'string' },
              assinatura_presente: { type: 'boolean' }
            }
          },
          assinatura_recebedor: {
            type: 'object',
            properties: {
              nome_recebedor: { type: 'string' },
              doc_recebedor: { type: 'string' },
              assinatura_presente: { type: 'boolean' }
            }
          }
        },
        required: [
          'cabecalho',
          'dados_veiculo',
          'dados_condutor',
          'infracao',
          'dados_agente',
          'assinatura_recebedor'
        ]
      }
    },
    systemInstruction: {
      parts: [
        {
          text: systemInstruction
        }
      ]
    }
  };

  try {
    const response = await fetch(url, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify(requestBody)
    });

    if (!response.ok) {
      const errorText = await response.text();
      throw new Error(`Erro na API do Gemini: ${response.status} - ${errorText}`);
    }

    const responseData = await response.json();
    
    if (!responseData.candidates || responseData.candidates.length === 0) {
      throw new Error('Resposta da API do Gemini está vazia');
    }

    const textResponse = responseData.candidates[0]?.content?.parts?.[0]?.text;
    if (!textResponse) {
      throw new Error('Resposta da API do Gemini não contém texto');
    }

    // Parse do JSON retornado
    const result: GeminiResponse = JSON.parse(textResponse);
    return result;
  } catch (error) {
    console.error('Erro ao processar imagem:', error);
    throw error;
  }
}

// Função principal de exemplo
async function main() {
  const apiKey = process.env.GEMINI_API_KEY;
  
  if (!apiKey) {
    console.error('Erro: GEMINI_API_KEY não configurada');
    console.error('Configure a variável de ambiente: export GEMINI_API_KEY=sua_chave_aqui');
    process.exit(1);
  }

  // Exemplo de uso
  // Substitua 'caminho/para/imagem.jpg' pelo caminho real da imagem
  const imagemPath = process.argv[2] || 'caminho/para/imagem.jpg';

  if (!fs.existsSync(imagemPath)) {
    console.error(`Erro: Arquivo não encontrado: ${imagemPath}`);
    console.error('Uso: npm run processar-imagem <caminho-da-imagem>');
    process.exit(1);
  }

  try {
    console.log('Processando imagem...');
    const resultado = await processarImagemMulta(imagemPath, apiKey);
    console.log('\n=== Resultado da Extração ===');
    console.log(JSON.stringify(resultado, null, 2));
  } catch (error) {
    console.error('Erro ao processar imagem:', error);
    process.exit(1);
  }
}

// Executar apenas se for o arquivo principal
if (require.main === module) {
  main();
}

export { processarImagemMulta, GeminiResponse };
  