# Validação de Requisitos - APS GameStore

## Status: ✅ TODOS OS REQUISITOS ATENDIDOS

Este documento comprova que a aplicação **GameStore** desenvolvida em **.NET 9** atende a todos os 9 requisitos obrigatórios da atividade prática supervisionada (APS).

---

## 1. Estrutura em 4 Camadas ✅

### Localização e Conteúdo:

#### a) **Camada de Domínio** (`/Domain`)
- **Entidades Ricas**: `Category.cs`, `Game.cs`, `Entity.cs`
- **Validações Personalizadas**: `Domain/Validations/`
  - `MinimumPriceAttribute.cs` - Validação de preço mínimo
  - `ValidGameTitleAttribute.cs` - Validação de título do jogo

**Demonstração**:
```csharp
// Domain/Entities/Game.cs
public class Game : Entity
{
    [Required(ErrorMessage = "O título do jogo é obrigatório")]
    [StringLength(200, MinimumLength = 2)]
    public string Title { get; private set; }
    
    public void RemoveStock(int quantity)
    {
        if (Stock - quantity < 0)
            throw new InvalidOperationException("Estoque insuficiente");
        Stock -= quantity;
    }
}
