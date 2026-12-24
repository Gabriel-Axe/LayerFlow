// WARN: Copia de outro arquivo de mesmo nome

using LayerFlow.Domain.Entities;

// WARN: Acabei de lembrar que nao chegeui a pensar entre int vs long na codebase
public record MaterialEstoqueBaixoDto(
    string Nome,
    int MaterialId, 
    int QuantidadeFaltante,
    bool Ativo);
