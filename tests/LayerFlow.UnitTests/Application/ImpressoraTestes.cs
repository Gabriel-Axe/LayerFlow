namespace LayerFlow.UnitTests.Application;

public class ImpressoraTestes
{
  [Fact]
  public void Impressora_RejeitaImpressao_QuandoFaltaMaterial()
  {

    // TODO: Tenho quase certeza de que este modo de utilizar a "impressao" esta
    // errado, no entanto nao ha muiot o que fazer ate eu criar os servicos e entender como realizar isto

    var impressora = ImpressoraComValoresPadrao(); 
    // TODO: Para fins de simplificar as coisas, a tecnologia padrao
    // (em testes) sera SLA, que utiliza apenas resina
    // TODO: Decidir em utilizar entre Construtor e Fabrica
    var material = MaterialConstrutor.EmGramas(5).ResinaPadrao(); 
    // TODO: Definir o que "ResinaPadrao" significa
    Assert.ThrowsAnyAsync(() => impressora.Imprimir());
  }
}
