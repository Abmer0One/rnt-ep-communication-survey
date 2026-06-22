# Script de Publicação - Plataforma de Inquérito RNT-EP
# Este script publica a aplicação para o servidor

param(
    [string]$Configuration = "Release",
    [string]$OutputPath = "..\publish",
    [string]$Runtime = "win-x64"
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  PUBLICAÇÃO - Plataforma RNT-EP" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Verificar se está na pasta correta
if (-not (Test-Path "RntSurvey.Web.csproj")) {
    Write-Host "ERRO: Não está na pasta do projeto Web!" -ForegroundColor Red
    Write-Host "Execute este script a partir da pasta: RntSurvey.Web" -ForegroundColor Yellow
    exit 1
}

# Limpar publicação anterior
Write-Host "1. A limpar publicação anterior..." -ForegroundColor Yellow
if (Test-Path $OutputPath) {
    Remove-Item -Path $OutputPath -Recurse -Force
}

# Restaurar pacotes
Write-Host "2. A restaurar pacotes NuGet..." -ForegroundColor Yellow
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERRO: Falha ao restaurar pacotes!" -ForegroundColor Red
    exit 1
}

# Compilar solução completa
Write-Host "3. A compilar solução..." -ForegroundColor Yellow
dotnet build --configuration $Configuration --no-restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERRO: Falha na compilação!" -ForegroundColor Red
    exit 1
}

# Publicar aplicação
Write-Host "4. A publicar aplicação..." -ForegroundColor Yellow
dotnet publish RntSurvey.Web.csproj `
    --configuration $Configuration `
    --output $OutputPath `
    --runtime $Runtime `
    --self-contained true `
    -p:PublishSingleFile=false `
    --no-build

if ($LASTEXITCODE -ne 0) {
    Write-Host "ERRO: Falha na publicação!" -ForegroundColor Red
    exit 1
}

# Copiar arquivos adicionais
Write-Host "5. A copiar arquivos de configuração..." -ForegroundColor Yellow

# Criar pasta de logs
New-Item -ItemType Directory -Path "$OutputPath\logs" -Force | Out-Null

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "  PUBLICAÇÃO CONCLUÍDA COM SUCESSO!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Pasta de publicação: $OutputPath" -ForegroundColor Cyan
Write-Host ""
Write-Host "PRÓXIMOS PASSOS:" -ForegroundColor Yellow
Write-Host "1. Configure appsettings.Production.json com:" -ForegroundColor White
Write-Host "   - String de conexão do SQL Server do servidor" -ForegroundColor Gray
Write-Host "   - Configurações do Active Directory (se necessário)" -ForegroundColor Gray
Write-Host ""
Write-Host "2. Copie a pasta 'publish' para o servidor" -ForegroundColor White
Write-Host ""
Write-Host "3. No servidor, instale o .NET 9 Hosting Bundle" -ForegroundColor White
Write-Host "   https://dotnet.microsoft.com/download/dotnet/9.0" -ForegroundColor Gray
Write-Host ""
Write-Host "4. Configure o IIS conforme o GUIA_DEPLOY.md" -ForegroundColor White
Write-Host ""
