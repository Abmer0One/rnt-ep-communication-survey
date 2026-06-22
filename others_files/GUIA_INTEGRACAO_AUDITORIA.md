# 📋 GUIA DE INTEGRAÇÃO - SISTEMA DE AUDITORIA

## ✅ O que já está implementado:

1. ✅ Login/Logout - AccountController
2. ✅ Create Inquérito - InqueritosController

---

## 🔧 Como integrar nos demais controllers:

### **Passo 1: Adicionar dependência**

No construtor do controller, adicione:

```csharp
private readonly AuditService _auditService;

public NomeController(..., AuditService auditService)
{
    // ... outros
    _auditService = auditService;
}
```

### **Passo 2: Registrar logs nas ações**

#### **CREATE:**
```csharp
var entidade = await _service.CreateAsync(dto);

await _auditService.RegistrarAsync(
    acao: AuditTipoAcao.Create,
    entidade: "NomeEntidade",
    entidadeId: entidade.Id,
    descricao: $"Entidade 'X' criada"
);
```

#### **UPDATE:**
```csharp
var entidadeAntiga = await _service.GetByIdAsync(id);
await _service.UpdateAsync(id, dto);

await _auditService.RegistrarAsync(
    acao: AuditTipoAcao.Update,
    entidade: "NomeEntidade",
    entidadeId: id,
    descricao: $"Entidade 'X' atualizada",
    dadosAntigos: entidadeAntiga,
    dadosNovos: dto
);
```

#### **DELETE:**
```csharp
var entidade = await _service.GetByIdAsync(id);
await _service.DeleteAsync(id);

await _auditService.RegistrarAsync(
    acao: AuditTipoAcao.Delete,
    entidade: "NomeEntidade",
    entidadeId: id,
    descricao: $"Entidade 'X' excluída",
    dadosAntigos: entidade
);
```

#### **SUBMIT (Resposta de Inquérito):**
```csharp
await _auditService.RegistrarAsync(
    acao: AuditTipoAcao.Submit,
    entidade: "RespostaInquerito",
    entidadeId: respostaId,
    descricao: $"Resposta do inquérito submetida"
);
```

---

## 📝 Controllers que precisam de integração:

### **1. InqueritosController** (parcialmente feito)
- ✅ Create - FEITO
- ⏳ Update - ADICIONAR
- ⏳ Delete - ADICIONAR
- ⏳ GerarTokenAcesso - ADICIONAR
- ⏳ DesativarToken - ADICIONAR

### **2. QuestoesController**
- ⏳ Create
- ⏳ Update
- ⏳ Delete

### **3. AreasController**
- ⏳ Create
- ⏳ Update
- ⏳ Delete

### **4. UsuariosController**
- ⏳ Create
- ⏳ Update
- ⏳ Delete
- ⏳ Ativar/Desativar

### **5. IndicadoresController**
- ⏳ Create
- ⏳ Update
- ⏳ Delete

### **6. PublicoController**
- ⏳ Submit (Resposta de inquérito)

---

## 🎯 Próximos Passos:

1. Executar script SQL: `script_audit_logs.sql`
2. Integrar auditoria nos controllers restantes (seguir guia acima)
3. Criar controller e views de visualização de logs
4. Testar sistema completo

---

## 📊 Tipos de Ações Disponíveis:

```csharp
AuditTipoAcao.Create    // Criação de entidade
AuditTipoAcao.Update    // Atualização de entidade
AuditTipoAcao.Delete    // Exclusão de entidade
AuditTipoAcao.Login     // Login de usuário
AuditTipoAcao.Logout    // Logout de usuário
AuditTipoAcao.View      // Visualização
AuditTipoAcao.Export    // Exportação de dados
AuditTipoAcao.Submit    // Submissão (formulários, respostas)
```

---

## 💡 Exemplo Completo (Update):

```csharp
[HttpPost]
public async Task<IActionResult> Edit(int id, InqueritoUpdateDto dto)
{
    if (!ModelState.IsValid)
        return View(dto);

    // Buscar dados antigos
    var inqueritoAntigo = await _inqueritoService.GetByIdAsync(id);
    
    // Atualizar
    await _inqueritoService.UpdateAsync(id, dto);
    
    // Registrar auditoria
    await _auditService.RegistrarAsync(
        acao: AuditTipoAcao.Update,
        entidade: "Inquerito",
        entidadeId: id,
        descricao: $"Inquérito '{dto.Titulo}' atualizado",
        dadosAntigos: new { inqueritoAntigo.Titulo, inqueritoAntigo.Descricao },
        dadosNovos: new { dto.Titulo, dto.Descricao }
    );
    
    return RedirectToAction(nameof(Index));
}
```
