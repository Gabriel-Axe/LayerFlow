namespace LayerFlow.UnitTests.Domain;

// WARN: Colocar excecoes corretas ao inves de um Exception generico

public class OrcamentoTests
{
  // WARN: Preciso adiconar m a literais decimais em C#
  // Round arredonda pra 0 casas decimais, preciso especificar 2
  const decimal material = 1m;
  const decimal energia = 2m;
  const decimal maquina = 3m;
  const decimal maoDeObra = 4m;
  const decimal pecas = 5m;
  const decimal frete = 6m;

  // WARN: E se isto der problemas com decimal e precisao e wtvr?
  const decimal totalCusto = material + energia + maquina + maoDeObra;
  const decimal totalValor = pecas + frete;

  const TimeSpan orcamento_dias_de_validade = TimeSpan.FromDays(2);

  public OrcamentoConstrutor OrcamentoConstrutorComValoresPadrao()
  {
    var construtor = OrcamentoConstrutor
                      .ComCustoMaterial(material)
                      .ComCustoEnergia(energia)
    									.ComCustoMaquina(maquina)
    									.ComCustoMaoDeObra(maoDeObra)
    									.ComValorPecas(pecas)
    									.ComValorFrete(frete);

    return construtor;
  }

  
  // TODO: Testes a realizar:
  // 1. Orcamento final eh arredondado ao ser requisitado (feito?)
  // 2. Construtor corretamente adiciona todos os valores no final (feito?)
  // 3. Orcamento com data de validade invalidada eh rejeitado (feito)
  // 4. Variavel exterior eh corretamente requisitada de appsettings.json? (futuramente)
  // 5. DataValidade corretamente eh uma adicao entre DataGeracao + ValidadeOrcamentoDias (feito...)

  // TODO: Entender
  // 1. Qual a diferenca entre valor e custo

  // WARN: Garantir:
  // 1. Nao depender de variaveis fixas em codigo (como faco isso nao sei)
  // - Aparentemente lido em appsettings.json por meio do Options Pattern
  // (IOptions<T>), anexo D
  // 2. Orcamento tem atributos que contribuem ao preco final (verificar em anotacoes mais detalhes)
  // 3. O preco final eh arrendodado
  // 4. `DataValidade é igual a DataGeracao + ValidadeOrcamentoDias`

  // WARN: Teste para funcoes utilitarias, nao sei aonde colocar
  // no momento
  [Fact]
  public void OrcamentoConstrutor_Rejeita_DadosIncompletos()
  {
    var construtor = new OrcamentoConstrutor();
    Assert.ThrowsAsync<Exception>(() => construtor.Construir());
  }

  [Fact]
  public void OrcamentoConstrutor_Rejeita_ConstrucaoPosValidadeExpirada()
  {
    var data_validade = DateTime.Now.Subtract(TimeSpan.FromDays(2));
    var construtor = new OrcamentoConstrutor()
                      .ComValidadeOrcamentoDias(data_validade); 

    Assert.ThrowsAsync<Exception>(() => construtor.Construir());
  }

  [Fact]
  public void Construtor_SomaPrecoFinal_Corretamente()
  {
    var orcamento = OrcamentoConstrutorComValoresPadrao().Construir();
    Assert.Equal(totalCusto, orcamento.CustoTotal);
    Assert.Equal(totalValor, orcamento.ValorTotal);
  }

  // WARN: Sera que encaixa melhor um Theory?
  [Fact]
  public void PrecoFinal_EhArredondadoCorretamente()
  {
    var orcamento = OrcamentoConstrutorComValoresPadrao().Construir();

    // NOTE: Por muito menos eu programo em ingles
    var custoArredondado = decimal.Round(totalCusto, 2); 
    var valorArredondado = decimal.Round(totalValor, 2);

    Assert.Equal(custoArredondado, orcamento.CustoTotal);
    Assert.Equal(valorArredondado, orcamento.ValorTotal);
  }

  public void DataValidade_CorretamenteSomada_DeAtributos()
  {
    var orcamento = OrcamentoConstrutor
                      .ComValidadeOrcamentoDias(orcamento_dias_de_validade)
                      .Construir();
    var data_validade = orcamento.DataValidade;
    var data_geracao = orcamento.DataGeracao;
    Assert.Equal(data_validade, data_geracao + orcamento_dias_de_validade);
  }
}

  // // WARN: Teste para funcoes utilitarias, nao sei aonde colocar
  // // no momento
  // [Fact]
  // public void OrcamentoConstrutor_Preenche_TodoDadoNecessario()
  // {
  //   var orcamento = OrcamentoConstrutorComValoresPadrao();
  //
  //   Assert.NotNull(orcamento.);
  // }
