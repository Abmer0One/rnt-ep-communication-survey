# Relatório de Atividades - Março 2026
## Plataforma de Inquérito RNT-EP

---

## 1. Sistema de Indicadores com Grupos de Questões

### Descrição
Implementação completa de um sistema de indicadores que permite agrupar questões relacionadas e analisá-las conjuntamente nos resultados.

### Funcionalidades Implementadas
- **Entidades**: Indicador, GrupoQuestoes
- **Atualização**: Questao (GrupoQuestoesId opcional), Inquerito (TemIndicadores)
- **Repositórios e Interfaces**: IIndicadorRepository, IGrupoQuestoesRepository
- **UnitOfWork**: Atualizado com novos repositórios
- **DTOs e Mappings**: IndicadorDto, GrupoQuestoesDto
- **Services e Controllers**: IndicadoresController, InqueritosController (ações de indicadores)
- **Views**: 
  - Gestão de indicadores (CRUD)
  - Configurar indicadores no inquérito
  - Selecionar indicador ao criar questão
  - View pública agrupada por indicador

### Scripts SQL
- `script_indicadores_sqlserver.sql` - Criação de tabelas e colunas

---

## 2. Configuração de Gráficos por Indicador

### Descrição
Sistema que permite configurar o tipo de gráfico e cores para cada indicador, possibilitando visualizações personalizadas nos resultados.

### Funcionalidades Implementadas
- **Campos adicionados**: TipoGrafico, CorPrimaria, CorSecundaria na entidade Indicador
- **Enum**: TipoGrafico (Pizza=1, Barra=2, Linha=3, Doughnut=4, Radar=5)
- **Serviço**: IndicadorResultadoService para cálculo de resultados
- **DTOs**: IndicadorResultadoDto, DadoGraficoIndicador
- **Views**: 
  - Configuração de gráfico no editar indicador
  - Exibição de gráficos na página de resultados

### Scripts SQL
- `script_graficos_indicadores_sqlserver.sql` - Adição de colunas de configuração

---

## 3. Correção de Bugs e Melhorias

### 3.1 Carregamento de Respostas na Listagem
**Problema**: Total de respostas não aparecia na listagem de inquéritos
**Solução**: Adicionado `.Include(i => i.Respostas)` nos métodos GetAllAsync, GetByAreaAsync e GetAtivosAsync do InqueritoRepository

### 3.2 View AccessDenied
**Problema**: Erro 404 ao aceder a funcionalidades restritas
**Solução**: Criada view `/Views/Shared/AccessDenied.cshtml`

### 3.3 Permissões de Indicadores
**Problema**: Apenas Admin podia aceder a indicadores
**Solução**: Alterado autorização para `[Authorize(Roles = "Admin,Gestor")]`

### 3.4 Mapeamento AutoMapper
**Problema**: Erro CS1061 - 'InqueritoDto' não contém definição para 'TemIndicadores'
**Solução**: Adicionada propriedade ao DTO e configurado mapeamento

### 3.5 Respostas Detalhadas
**Problema**: Erro de mapeamento ao ver respostas
**Solução**: Adicionados mapeamentos para RespostaInquerito e RespostaDetalhe

### 3.6 Total de Respostas em Detalhes
**Problema**: Valor não refletia na página de detalhes do inquérito
**Solução**: Adicionado `.Include(i => i.Respostas)` no GetWithQuestoesAsync

---

## 4. Exportação de Resultados em PDF

### Descrição
Sistema completo de exportação de resultados em formato PDF com resumo e detalhes.

### Funcionalidades Implementadas
- **Biblioteca**: QuestPDF (versão 2026.2.3)
- **Serviço**: ExportService com IExportService
- **Tipos de Exportação**:
  - Respostas Detalhadas: lista completa de todas as respostas
  - Resultados Consolidados: resumo estatístico por questão/indicador
- **Conteúdo do PDF**:
  - Resumo do inquérito (título, descrição, área, período, status)
  - Total de questões e respostas
  - Resultados por indicador (se aplicável)
  - Resultados por questão (distribuição de respostas)
  - Rodapé com data de geração

### Arquivos Modificados
- ExportService.cs
- ResultadosController.cs (ação Export)
- Details.cshtml (botão de exportação)
- Program.cs (registro do serviço e licença QuestPDF)

---

## 5. Taxa de Participação

### Descrição
Correção da fórmula de cálculo da taxa de participação no dashboard.

### Fórmula Anterior
```
Taxa = (Total de Respostas / Total de Inquéritos) × 100
```
(Problema: podia exceder 100%)

### Fórmula Nova
```
Taxa = (Total de Respostas / Total de Destinatários Esperados) × 100
```

### Implementação
- **Campo adicionado**: TotalDestinatariosEsperados (int?, nullable)
- **Entidades modificadas**: Inquerito
- **DTOs atualizados**: InqueritoDto, InqueritoCreateDto, InqueritoUpdateDto, InqueritoDetailDto
- **Serviço**: DashboardService atualizado com nova fórmula

### Script SQL
- `script_destinatarios_sqlserver.sql` - Adição da coluna

---

## 6. Scripts SQL Criados

| Script | Descrição |
|--------|-----------|
| `script_indicadores_sqlserver.sql` | Cria tabelas Indicadores e GruposQuestoes, adiciona colunas TemIndicadores e GrupoQuestoesId |
| `script_graficos_indicadores_sqlserver.sql` | Adiciona colunas TipoGrafico, CorPrimaria, CorSecundaria à tabela Indicadores |
| `script_destinatarios_sqlserver.sql` | Adiciona coluna TotalDestinatariosEsperados à tabela Inqueritos |

---

## 7. Arquivos Principais Modificados

### Domain
- Indicador.cs
- Inquerito.cs (TemIndicadores, TotalDestinatariosEsperados)
- TipoGrafico.cs (enum)

### Application
- DTOs (Indicador, Inquerito, Resposta)
- MappingProfile.cs
- IndicadorService.cs
- IndicadorResultadoService.cs
- ExportService.cs
- DashboardService.cs

### Infrastructure
- InqueritoRepository.cs
- RespostaInqueritoRepository.cs
- ApplicationDbContext.cs

### Web
- IndicadoresController.cs
- InqueritosController.cs
- ResultadosController.cs
- Views (Indicadores, Inqueritos, Resultados, Shared)
- Program.cs

---

## 8. Funcionalidades Operacionais

✅ **Gestão de Indicadores**
- Criar, editar, ativar/desativar indicadores
- Configurar tipo de gráfico e cores
- Associar indicadores a inquéritos

✅ **Gestão de Inquéritos**
- Definir total de destinatários esperados
- Ativar/desativar sistema de indicadores
- Configurar grupos de questões por indicador

✅ **Resultados**
- Visualização de gráficos por indicador
- Exportação em PDF (respostas detalhadas ou resultados consolidados)
- Resumo estatístico completo

✅ **Dashboard**
- Taxa de participação calculada corretamente
- Total de respostas atualizado em tempo real

---

## 9. Observações Técnicas

- **Arquitetura**: Clean Architecture (Domain, Application, Infrastructure, Web)
- **Padrões**: Repository Pattern, Unit of Work, DTOs, AutoMapper
- **Bibliotecas**: Entity Framework Core, QuestPDF, Bootstrap 5
- **Base de Dados**: SQL Server
- **Autenticação**: Active Directory integrado

---

**Data**: Março 2026
**Desenvolvedor**: [Nome do desenvolvedor]
**Projeto**: Plataforma de Inquérito RNT-EP
