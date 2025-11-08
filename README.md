# Como rodar:

## Com Visual Studio no Windows:

### 1. Executando o Backend (API)

**Pré-requisitos:**

* **SDK do .NET 6** (a versão exata, `6.0.428`, está no `global.json`) [**Link de Download Direto: .NET 6.0 SDK**](https://dotnet.microsoft.com/en-us/download/dotnet/6.0)
* **SQL Server Express LocalDB** (geralmente instalado com o Visual Studio)


1.  Navegue até a pasta do backend:
    ```bash
    cd backend
    ```
2.  Restaure as dependências do .NET (lê o `.csproj`):
    ```bash
    dotnet restore
    ```
3.  Execute as "Migrations" para criar seu banco de dados local (lê o `appsettings.json` para a connection string):
    ```bash
    dotnet ef database update
    ```
    (**Se der erro nessa etapa tente instalar:**)
    ```bash
    dotnet tool install --global dotnet-ef --version 6.0.30
    ```
    E execute o código acima denovo.
    
    Também deve ser possível baixar via interface do Visual Studio.
    
5.  Inicie a aplicação:
    ```bash
    dotnet run
    ```

### 2. Executando o Frontend

**Pré-requisitos:**

* **Node.js v24** ou superior (o projeto usa React 18).

---

1.  Abra *outro* terminal e navegue até a pasta do frontend:
    ```bash
    cd frontend
    ```
2.  Abra o .env.example e coloque a porta a ser utilizada pelo backend, se necessário. Por padrão, deixe como 5231 (ver a primeira nota abaixo). Além disso, renomeie esse arquivo para .env apenas.

3.  Restaure as dependências do Node (para ler o `package.json`):
    ```bash
    npm install
    ```
4.  Inicie a aplicação de desenvolvimento:
    ```bash
    npm start
    ```
5.  O frontend abrirá automaticamente no seu navegador, provavelmente em `http://localhost:3000`.


*Nota: Se as portas 3000 e 3001 estiverem ocupadas, o React irá sugerir uma nova porta (ex: 3002). Se isso acontecer, adicione a nova URL (ex: "http://localhost:3002") ao array "AllowedOrigins" no arquivo `backend/appsettings.Development.json` e reinicie o backend.*

*Nota²: A URL da API é definida no arquivo `frontend/.env`. Se o seu backend (API) iniciar em uma porta diferente de `http://localhost:5231`, por favor, atualize este arquivo e reinicie o frontend. Deve-se usar http para evitar problemas na execução.*


## Como Executar (Com Docker)

Este é o método recomendado, pois garante que o ambiente funcione em qualquer sistema operacional (Windows, macOS ou Linux).

### Pré-requisito

* **Docker Desktop** instalado e em execução.

---

### Executando

1.  Clone o repositório.
2.  Abra um terminal na **pasta raiz** do projeto (onde está o arquivo `docker-compose.yml`).
3.  Execute o seguinte comando:

    ```bash
    docker-compose up --build
    ```

**O que este comando faz?**
* `--build`: Constrói as imagens do frontend e do backend.
* `up`: Sobe os três contêineres (SQL Server, Backend e Frontend) e os conecta.
* O backend irá esperar o SQL Server, aplicar as migrações e popular o banco de dados automaticamente.

### Como Acessar

Após o build (pode demorar alguns minutos na primeira vez):

* **Frontend (Aplicação):** [http://localhost:3000](http://localhost:3000)

### Como Parar

1.  Volte ao terminal onde o docker-compose está rodando.
2.  Pressione `Ctrl+C`.
3.  Para remover os contêineres e o volume de dados (limpeza total), rode:
    ```bash
    docker-compose down -v
    ```
