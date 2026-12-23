namespace LayerFlow.Domain.Entities;

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Telefone { get; set; }
    public string Cep { get; set; }
    public string Logradouro { get; set; }
    public string Numero { get; set; }
    public string Complemento { get; set; }
    public string Bairro { get; set; }
    public string Cidade { get; set; }
    public string Uf { get; set; }

    // WARN: Implementando Atributos Basicos por Enquanto
    // public DateTime DataCadastro { get; set; }

    // WARN: Algo assim, verificar maneira exata
    // public ICollection<Pedido> Pedidos { get; set; }
    public void Atualizar(
      string? nome,
      string? email,
      string? telefone,
      string? cep,
      string? logradouro,
      string? numero,
      string? complemento,
      string? bairro,
      string? cidade,
      string? uf)
    {
      Nome = nome;
      Email = email;
      Telefone = telefone;
      Cep = cep;
      Logradouro = logradouro;
      Numero = numero;
      Complemento = complemento;
      Bairro = bairro;
      Cidade = cidade;
      Uf = uf;
    }
}
