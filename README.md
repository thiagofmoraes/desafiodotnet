# 🚀 Como Executar o Projeto

Este guia detalha os passos necessários para configurar e executar os projetos **Backend (.NET/Entity Framework Core)** e **Frontend (React/npm)**.

---

## 💻 1. Configuração e Execução do Backend (.NET)

O backend utiliza o **Entity Framework Core (EF Core)** para gerenciamento do banco de dados (SQL Server) e requer uma variável de ambiente para a senha.

### A. Navegação e Restauração de Pacotes

1.  Navegue até a pasta do backend:

    ```bash
    cd backend
    ```

2.  Restaure os pacotes NuGet necessários:

    ```bash
    dotnet restore
    ```

### B. Configuração da String de Conexão (Modificação Necessária)

Antes de executar as migrações, você deve **modificar a string de conexão** no seu arquivo `appsettings.json` ou `appsettings.Development.json` para refletir corretamente o endereço e a instância do seu SQL Server, **mantendo a variável de ambiente para a senha** (`Password=${DB_PASSWORD}`).

**Exemplo de String (Se estiver usando SQL Server Express/Standard):**

```json
"DefaultConnection": "Server=localhost,1433;Database=LeadManager;User Id=sa;Password=${DB_PASSWORD};TrustServerCertificate=True;"
```

**Exemplo de String (Se estiver usando SQL Server LocalDB):**

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LeadManager;Trusted_Connection=True;MultipleActiveResultSets=true"
```

### C. Configuração da Variável de Ambiente e Migração do Banco de Dados

1.  Defina a variável de ambiente para a senha do banco de dados.

    🚨 **ATENÇÃO:** A senha fornecida aqui **deve ser a senha do usuário `sa` (Super Administrador) da sua instância instalada do SQL Server.**

    ```bash
    $Env:DB_PASSWORD="SenhaForte123" 
    ```

2.  Verifique se a variável foi definida:

    ```bash
    echo $Env:DB_PASSWORD
    ```

3.  Execute as migrações e atualize o banco de dados:

    ```bash
    dotnet ef database update
    ```

### D. Execução do Backend

Após a migração, inicie a aplicação:

```bash
dotnet run
```

### E. Camada de testes
Para executar os testes unitários do backend, utilize o seguinte comando (a partir da raiz):
```bash
cd backend.Tests
```

```bash
dotnet test
```

---

## 🖥️ 2. Execução do Frontend (React)

1.  Navegue até a pasta do frontend:

    ```bash
    cd ../frontend
    ```

2.  Instale todas as dependências do Node.js:

    ```bash
    npm install
    ```

    *Aguarde a conclusão da instalação.*

3.  **Configure as Variáveis de Ambiente:**
    * Renomeie o arquivo `.env.example` para `.env`.
    * No arquivo `.env`, **confira e ajuste o endereço da API backend** se for diferente de `http://localhost:5231`.

4.  Inicie o servidor de desenvolvimento:

    ```bash
    npm start
    ```

---

## ⚠️ Solução de Problemas: Erro de Conexão SQL Server (Erro 10061)

Ao executar `dotnet ef database update`, pode ocorrer o erro **"Nenhuma conexão pôde ser feita porque a máquina de destino as recusou ativamente." (Error Number: 10061)**.

Este erro indica que o serviço SQL Server está rodando, mas **não está escutando conexões via TCP/IP na porta especificada** (como a 1433).

### Solução

1.  **Verifique o Status do Serviço:**
    * Abra o **Gerenciador de Configuração do SQL Server** (SQL Server Configuration Manager).
    * Em **Serviços do SQL Server**, certifique-se de que o serviço **SQL Server (SUA_INSTANCIA)** está **Em Execução**.

2.  **Habilite o TCP/IP:**
    * Em **Configuração de Rede do SQL Server** $\rightarrow$ **Protocolos para SUA_INSTANCIA**, verifique se o protocolo **TCP/IP** está **Habilitado**.

3.  **Configure a Porta (se necessário):**
    * Clique duas vezes em **TCP/IP**, vá para a aba **Endereços IP**.
    * Na seção **IPAll**, defina o campo **Porta TCP** como **1433** (se for o caso) ou a porta que você está usando.

4.  **Reinicie o Serviço:**
    * É **obrigatório reiniciar o serviço SQL Server** após qualquer alteração nos protocolos ou portas.