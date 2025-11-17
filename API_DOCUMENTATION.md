# Documentação da API - RNT-EP Pesquisa de Satisfação

## 📋 Visão Geral

API REST para o sistema de pesquisa de satisfação da comunicação interna da RNT-EP.

## 🔐 Autenticação

A maioria dos endpoints administrativos requer autenticação JWT.

### Obter Token de Acesso

```
POST /api/auth/login
```

**Corpo da Requisição:**
```json
{
  "username": "string",
  "password": "string"
}
```

**Resposta:**
```json
{
  "token": "string",
  "expiresIn": "integer"
}
```

## 🌐 Endpoints Públicos

### Obter Pesquisa Ativa

```
GET /api/public/survey
```

**Resposta:**
```json
{
  "surveyId": "integer",
  "title": "string",
  "description": "string",
  "startDate": "datetime",
  "endDate": "datetime",
  "isActive": "boolean",
  "questions": [
    {
      "questionId": "integer",
      "questionText": "string",
      "questionType": "string",
      "questionOrder": "integer",
      "isRequired": "boolean"
    }
  ]
}
```

### Submeter Respostas

```
POST /api/public/submit
```

**Corpo da Requisição:**
```json
{
  "surveyId": "integer",
  "demographics": {
    "direction": "string",
    "position": "string",
    "ageRange": "string",
    "gender": "string"
  },
  "satisfactionAnswers": [
    {
      "questionId": "integer",
      "rating": "integer"
    }
  ],
  "comment": "string"
}
```

**Resposta:**
```json
{
  "success": "boolean",
  "message": "string"
}
```

## 🔒 Endpoints Administrativos

### Dashboard

```
GET /api/admin/dashboard
Authorization: Bearer {token}
```

**Resposta:**
```json
{
  "totalSubmissions": "integer",
  "averageSatisfaction": "number",
  "submissionsByDepartment": {
    "departmentName": "count"
  },
  "submissionsByAgeRange": {
    "ageRange": "count"
  },
  "submissionsByGender": {
    "gender": "count"
  },
  "satisfactionByCategory": {
    "category": "average"
  }
}
```

### Listar Pesquisas

```
GET /api/admin/surveys
Authorization: Bearer {token}
```

**Resposta:**
```json
[
  {
    "surveyId": "integer",
    "title": "string",
    "description": "string",
    "startDate": "datetime",
    "endDate": "datetime",
    "isActive": "boolean",
    "createdAt": "datetime",
    "updatedAt": "datetime"
  }
]
```

### Criar Pesquisa

```
POST /api/admin/surveys
Authorization: Bearer {token}
```

**Corpo da Requisição:**
```json
{
  "title": "string",
  "description": "string",
  "startDate": "datetime",
  "endDate": "datetime",
  "isActive": "boolean",
  "questions": [
    {
      "questionText": "string",
      "questionType": "string",
      "questionOrder": "integer",
      "isRequired": "boolean"
    }
  ]
}
```

**Resposta:**
```json
{
  "surveyId": "integer",
  "success": "boolean",
  "message": "string"
}
```

### Obter Resultados

```
GET /api/admin/results/{surveyId}
Authorization: Bearer {token}
```

**Resposta:**
```json
{
  "survey": {
    "surveyId": "integer",
    "title": "string",
    "description": "string"
  },
  "submissions": [
    {
      "submissionId": "integer",
      "submittedAt": "datetime",
      "answers": [
        {
          "questionId": "integer",
          "questionText": "string",
          "rating": "integer",
          "comment": "string"
        }
      ]
    }
  ]
}
```

### Exportar Resultados

```
GET /api/admin/export/{surveyId}
Authorization: Bearer {token}
```

**Resposta:**
Arquivo Excel (.xlsx) com os resultados da pesquisa.

## 📤 Códigos de Status HTTP

- `200 OK` - Requisição bem-sucedida
- `201 Created` - Recurso criado com sucesso
- `400 Bad Request` - Requisição inválida
- `401 Unauthorized` - Não autenticado
- `403 Forbidden` - Acesso negado
- `404 Not Found` - Recurso não encontrado
- `500 Internal Server Error` - Erro interno do servidor

## 🛡️ Segurança

- Todas as senhas são armazenadas com hash BCrypt
- Tokens JWT com expiração de 24 horas
- Validação de entrada em todos os endpoints
- Proteção contra SQL Injection através do Entity Framework
- Rate limiting para prevenir abusos

## 📊 Estrutura de Dados

### Usuário
```json
{
  "userId": "integer",
  "username": "string",
  "email": "string",
  "fullName": "string",
  "role": "string",
  "isActive": "boolean",
  "createdAt": "datetime",
  "updatedAt": "datetime"
}
```

### Pesquisa
```json
{
  "surveyId": "integer",
  "title": "string",
  "description": "string",
  "startDate": "datetime",
  "endDate": "datetime",
  "isActive": "boolean",
  "createdBy": "integer",
  "createdAt": "datetime",
  "updatedAt": "datetime"
}
```

### Questão
```json
{
  "questionId": "integer",
  "surveyId": "integer",
  "questionText": "string",
  "questionType": "string",
  "questionOrder": "integer",
  "isRequired": "boolean",
  "createdAt": "datetime",
  "updatedAt": "datetime"
}
```

### Submissão
```json
{
  "submissionId": "integer",
  "surveyId": "integer",
  "sessionHash": "string",
  "submittedAt": "datetime"
}
```

### Resposta
```json
{
  "answerId": "integer",
  "submissionId": "integer",
  "questionId": "integer",
  "rating": "integer",
  "comment": "string"
}
```