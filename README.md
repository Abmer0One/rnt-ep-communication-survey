# RNT-EP Pesquisa de Satisfação da Comunicação Interna

Sistema web para realização e análise de pesquisas de satisfação sobre a comunicação interna da RNT-EP.

## 📋 Descrição

Esta aplicação permite que os colaboradores da RNT-EP respondam anonimamente a pesquisas de satisfação sobre a comunicação interna, e que os administradores analisem os resultados em tempo real.

## 🏗️ Tecnologias Utilizadas

- **Linguagem:** C# (.NET 9.0)
- **Framework:** ASP.NET Core MVC
- **Banco de Dados:** Microsoft SQL Server
- **ORM:** Entity Framework Core
- **Autenticação:** ASP.NET Core Identity + JWT
- **Exportação:** ClosedXML (Excel)
- **Gráficos:** Chart.js
- **Estilo:** Bootstrap 5

## 🚀 Configuração e Instalação

### Pré-requisitos

- .NET 9.0 SDK
- SQL Server (Express ou superior)
- Visual Studio 2022 ou VS Code

### Passos para Execução

1. **Clone o repositório:**
   ```bash
   git clone <url-do-repositorio>
   cd RNT.Comunicacao
   ```

2. **Configure a string de conexão:**
   Edite o arquivo `appsettings.json` e atualize a string de conexão:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=SEU_SERVIDOR;Database=RNT_ComunicacaoDB;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

3. **Crie o banco de dados:**
   ```bash
   dotnet ef database update
   ```

4. **Execute a aplicação:**
   ```bash
   dotnet run
   ```

5. **Acesse a aplicação:**
   Abra o navegador em `http://localhost:5000`

## 🔐 Credenciais Padrão

- **Usuário Administrador:** `rntadmin`
- **Email:** `admin@rnt-ep.ao`
- **Senha:** `RNT@2025Admin`

## 📊 Funcionalidades

### Área Pública (Colaboradores)
- Página inicial com pesquisa ativa
- Formulário de pesquisa com 4 campos demográficos
- 9 perguntas de satisfação (escala Likert 1-5)
- Campo opcional de sugestões
- Sistema de anonimato com SessionHash
- Mensagem de confirmação após envio

### Área Administrativa
- Login com autenticação JWT
- Dashboard com métricas gerais
- Gestão de pesquisas (criar, editar, excluir)
- Análise de resultados com filtros
- Exportação para Excel (.xlsx)
- Gráficos dinâmicos

## 🗄️ Estrutura do Banco de Dados

O banco de dados é criado automaticamente com as seguintes tabelas:
- `Users` - Usuários do sistema
- `Surveys` - Pesquisas
- `Questions` - Questões das pesquisas
- `SurveySubmissions` - Respostas das pesquisas
- `SubmissionAnswers` - Respostas individuais

## 📈 Dados Iniciais

Após a primeira execução, o sistema cria automaticamente:
- Usuário administrador padrão
- Pesquisa inicial de satisfação da comunicação interna

## 🛡️ Segurança

- Hash de senhas com BCrypt
- Anonimato garantido com SessionHash (SHA256 + segredo do servidor)
- Proteção contra CSRF
- Rate limiting
- Headers de segurança (HSTS, HTTPS)

## 🎨 Personalização

O sistema utiliza o tema corporativo da RNT-EP:
- Azul escuro RNT: `#1e3a8a`
- Branco: `#ffffff`
- Cinza claro: `#f3f4f6`
- Verde sucesso: `#10b981`
- Vermelho erro: `#ef4444`

## 📤 Exportação de Dados

Os resultados podem ser exportados para Excel com formatação profissional, incluindo:
- Dados demográficos
- Respostas das questões de satisfação
- Comentários dos colaboradores

## 🤝 Suporte

Para suporte, entre em contato com o administrador do sistema.

## 📄 Licença

Este projeto é de uso exclusivo da RNT-EP.