# Taskhub — Demo de Gestão de Tarefas + IA (Semantic Kernel)

## 1) Pré-requisitos
- **.NET SDK** 8.x  
- **Node.js** 18+ e **npm**  
- **SQL Server** (LocalDB ou instância)  
- Chave de **OpenAI** *ou* **Azure OpenAI**

---

## 2) Como rodar (passo a passo)

### 2.1 Backend (Web.Host)

1) **Configurar banco e IA**  
   Edite `appsettings.json` (projeto Web.Host):
   ```json
   {
     "ConnectionStrings": {
       "Default": "Server=(localdb)\MSSQLLocalDB;Database=Taskhub;Trusted_Connection=True;"
     },
     "AI": {
       "Provider": "OpenAI",      // ou "AzureOpenAI"
       "Model": "gpt-4o-mini"     // ou o deployment do Azure
     }
   }
   ```
   Defina a **API key** com User Secrets (não vai para o git):
   ```bash
   cd src/MyCompany.Taskhub.Web.Host
   dotnet user-secrets init
   dotnet user-secrets set "AI:ApiKey" "<SUA_CHAVE_AQUI>"
   # (Azure) dotnet user-secrets set "AI:Endpoint" "https://<recurso>.openai.azure.com/"
   # (Azure) dotnet user-secrets set "AI:AzureApiKey" "<SUA_CHAVE_AZURE>"
   ```

2) **Registrar o Semantic Kernel**  
   Em `Startup.cs` (Web.Host), dentro de `ConfigureServices`:
   ```csharp
   using MyCompany.Taskhub.SemanticKernel; // extensão AddSemanticKernel
   services.AddSemanticKernel(_appConfiguration);
   ```

3) **Subir o host**  
   ```bash
   dotnet run
   ```
   A API sobe com Swagger em `https://localhost:<porta>/swagger`.

### 2.2 Frontend (Angular)
```bash
cd angular
npm install
npm start
```
Acesse `http://localhost:<porta-angular>/` e navegue até **Tasks**.

---

## 3) Entidade Task (resumo e decisões de design)

**Campos principais**
- `Title`, `Description`, `AcceptanceCriteria`: descrição clara + critérios de aceite.  
- `Priority` (`0..3` = Low/Medium/High/Critical) e `Status` (`0..4` = Backlog/InProgress/Blocked/Done/Canceled).  
- `StartDate`, `DueDate` (+ derivado `IsOverdue`), `EstimateHours`, `StoryPoints`.  
- `LabelsCsv`: tags normalizadas com `;` para filtros/agrupamentos.

**Campos de IA**
- `AiPriorityScore` (double), `AiPriorityRank` (int), `AiPriorityReason` (string).

**Decisões de design**
- Prioridade/Status numéricos para ordenação simples.  
- Datas e estimativas ajudam a ponderar **urgência × impacto**.  
- Persistir `Ai*` permite auditoria e exibição direta no frontend.

---

## 5) Semantic Kernel (o que é e como usamos)

**O que é**  
SDK da Microsoft para integrar modelos generativos (OpenAI/Azure OpenAI) em apps .NET, com serviços prontos (chat/completion) e integração nativa com DI.

**Como usamos no Taskhub**
- Registro via `services.AddSemanticKernel(...)`, lendo `AI:Provider/Model` do `appsettings` e a **API key** de *user-secrets*.  
- Serviço `TaskPrioritizer`:
  1. Carrega tasks (lista específica ou N recentes),
  2. Envia prompt compacto ao `IChatCompletionService`,
  3. Recebe JSON `{ id, rank, score, reason }` e **persiste** nos campos `Ai*`,
  4. **Fallback** determinístico quando a IA não está disponível (priorização local por prioridade/status/vencimento).
- No frontend, um botão **“Prioritize”** aciona o endpoint e a tabela mostra **AI Rank/Score/Reason**.
