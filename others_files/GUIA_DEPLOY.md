# Guia de Publicação - Plataforma de Inquérito RNT-EP

## 📋 REQUISITOS DO SERVIDOR (Windows Server 2012 R2)

### 1. Software Necessário

| Componente | Versão | Download |
|------------|--------|----------|
| .NET 9 Hosting Bundle | 9.0.x | https://dotnet.microsoft.com/download/dotnet/9.0 |
| SQL Server | 2016+ ou Express | https://www.microsoft.com/sql-server |
| IIS | 8.5+ | Incluído no Windows Server |

### 2. Configurações do IIS Necessárias

No Server Manager, instale os seguintes recursos:

```
Web Server (IIS) > Web Server > Application Development:
  ✓ .NET Extensibility 4.8
  ✓ ASP.NET 4.8
  ✓ ISAPI Extensions
  ✓ ISAPI Filters

Web Server (IIS) > Web Server > Common HTTP Features:
  ✓ Default Document
  ✓ Directory Browsing
  ✓ HTTP Errors
  ✓ Static Content

Web Server (IIS) > Web Server > Health and Diagnostics:
  ✓ HTTP Logging

Web Server (IIS) > Web Server > Performance:
  ✓ Static Content Compression

Web Server (IIS) > Web Server > Security:
  ✓ Request Filtering
  ✓ Windows Authentication (opcional)
```

### 3. Instalação do .NET 9 Hosting Bundle

1. Baixe o **ASP.NET Core Runtime 9.0.x - Windows Hosting Bundle**
2. Execute o instalador no servidor
3. Reinicie o IIS:
   ```powershell
   iisreset /restart
   ```

## 🚀 PASSO A PASSO DA PUBLICAÇÃO

### PASSO 1: Publicar a Aplicação (Máquina de Desenvolvimento)

1. Abra o PowerShell na pasta `RntSurvey.Web`:
   ```powershell
   cd "c:\Users\amota\Documents\PROJECTS\INQUERITO\app_web\RntSurvey.Web"
   ```

2. Execute o script de publicação:
   ```powershell
   .\publish.ps1
   ```

3. Será criada a pasta `app_web\publish` com todos os arquivos

### PASSO 2: Configurar Connection String

Edite o arquivo `publish\appsettings.Production.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=NOME_DO_SERVIDOR_SQL;Database=RNTSurvey_Plataforma;User Id=sa;Password=SUA_SENHA_AQUI;TrustServerCertificate=True;"
  }
}
```

### PASSO 3: Copiar para o Servidor

1. Copie toda a pasta `publish` para o servidor:
   ```
   C:\inetpub\wwwroot\RNTSurvey\
   ```

2. Ou use compartilhamento de rede:
   ```powershell
   robocopy "C:\...\publish" "\\SERVIDOR\C$\inetpub\wwwroot\RNTSurvey" /E
   ```

### PASSO 4: Configurar Base de Dados no Servidor

1. Execute o script SQL para criar a base de dados:
   ```sql
   -- No SQL Server Management Studio do servidor
   -- Execute o script: script123.sql
   ```

2. Verifique a conectividade:
   ```powershell
   Test-NetConnection -ComputerName NOME_DO_SERVIDOR_SQL -Port 1433
   ```

### PASSO 5: Configurar IIS

1. Abra o **IIS Manager** (inetmgr)

2. Crie um novo Application Pool:
   - Nome: `RNTSurveyAppPool`
   - .NET CLR version: **No Managed Code**
   - Managed pipeline mode: **Integrated**
   - Identity: **ApplicationPoolIdentity** (ou conta de domínio se usar AD)

3. Crie um novo Site:
   - Site name: `RNTSurvey`
   - Application pool: `RNTSurveyAppPool`
   - Physical path: `C:\inetpub\wwwroot\RNTSurvey`
   - Binding: 
     - Type: HTTP
     - IP address: All Unassigned
     - Port: 80
     - Host name: (deixe em branco para IP) ou `inquérito.rnt.local`

4. Configurações adicionais do site:
   - Authentication:
     - Anonymous Authentication: **Enabled**
     - Windows Authentication: **Disabled** (ou Enabled se usar AD)
   
   - Request Filtering:
     - Allow double escaping: **True** (se necessário)

### PASSO 6: Permissões

1. Dê permissões à pasta:
   ```powershell
   icacls "C:\inetpub\wwwroot\RNTSurvey" /grant "IIS AppPool\RNTSurveyAppPool:(OI)(CI)M" /T
   ```

2. Se usar conta de domínio:
   ```powershell
   icacls "C:\inetpub\wwwroot\RNTSurvey" /grant "DOMINIO\ContaServico:(OI)(CI)M" /T
   ```

### PASSO 7: Configurar Firewall

Abra as portas necessárias:
```powershell
# Porta HTTP
netsh advfirewall firewall add rule name="RNTSurvey HTTP" dir=in action=allow protocol=tcp localport=80

# Porta HTTPS (se usar SSL)
netsh advfirewall firewall add rule name="RNTSurvey HTTPS" dir=in action=allow protocol=tcp localport=443

# Porta SQL Server (se na mesma máquina)
netsh advfirewall firewall add rule name="SQL Server" dir=in action=allow protocol=tcp localport=1433
```

### PASSO 8: Testar a Aplicação

1. Acesse no browser do servidor:
   ```
   http://localhost
   ```

2. Ou pelo IP/nome do servidor:
   ```
   http://NOME_DO_SERVIDOR
   http://192.168.1.100
   ```

## 🔧 CONFIGURAÇÃO DO ACTIVE DIRECTORY (Opcional)

Se o servidor estiver no domínio RNT:

1. Edite `appsettings.Production.json`:
   ```json
   {
     "ActiveDirectory": {
       "Server": "rnt.local",
       "Port": 389,
       "Domain": "RNT",
       "SearchBase": "DC=rnt,DC=local",
       "UseSsl": false
     }
   }
   ```

2. A conta do Application Pool precisa de permissões para ler o AD

## 📊 MONITORAMENTO

### Logs da Aplicação

Os logs estão em:
```
C:\inetpub\wwwroot\RNTSurvey\logs\
```

### Logs do IIS

```
C:\inetpub\logs\LogFiles\
```

### Event Viewer

Verifique erros em:
- Windows Logs > Application
- Applications and Services Logs > Microsoft > Windows > IIS-Logging

## 🔄 ATUALIZAÇÃO DA APLICAÇÃO

Para atualizar para uma nova versão:

1. Pare o site no IIS
2. Faça backup da pasta atual:
   ```powershell
   Rename-Item "C:\inetpub\wwwroot\RNTSurvey" "C:\inetpub\wwwroot\RNTSurvey_backup_$(Get-Date -Format 'yyyyMMdd')"
   ```
3. Copie a nova pasta `publish`
4. Inicie o site

## 🛠️ RESOLUÇÃO DE PROBLEMAS

### Erro 500.19
```powershell
# Reinstalar o Hosting Bundle
# Ou verificar se o .NET 9 está instalado:
dotnet --list-runtimes
```

### Erro de Conexão SQL
```powershell
# Testar conexão
Test-NetConnection -ComputerName SERVIDOR_SQL -Port 1433

# Verificar se o SQL Server aceita conexões TCP
# SQL Server Configuration Manager > SQL Server Network Configuration > Protocols for MSSQLSERVER > TCP/IP = Enabled
```

### Permissões Negadas
```powershell
# Verificar identidade do Application Pool
# IIS > Application Pools > RNTSurveyAppPool > Advanced Settings > Identity

# Conceder permissões
icacls "C:\inetpub\wwwroot\RNTSurvey" /grant "IIS AppPool\RNTSurveyAppPool:(OI)(CI)F" /T
```

## 📞 SUPORTE

Em caso de problemas, verifique:
1. Logs da aplicação em `/logs`
2. Logs do IIS em `/inetpub/logs`
3. Event Viewer do Windows
4. Conectividade com SQL Server
