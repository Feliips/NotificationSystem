# 📩 Notification System - Factory Method em C#

Projeto acadêmico desenvolvido para demonstrar a implementação do padrão de projeto **Factory Method** utilizando a linguagem **C#** em uma aplicação do tipo **Console Application**.

---

# 📚 Sobre o Projeto

O sistema simula um serviço de notificações multicanal, permitindo o envio de mensagens através de diferentes meios de comunicação, como:

- 📧 E-mail
- 📱 SMS

---

# 🎯 Objetivo do Projeto

O principal objetivo deste projeto é demonstrar como o padrão de projeto **Factory Method** pode ser utilizado para desacoplar a criação de objetos da lógica principal da aplicação.

Com isso, o sistema se torna:

- Mais organizado
- Mais flexível
- Mais fácil de manter
- Fácil de expandir futuramente

---

# 🧠 O que é o Factory Method?

O **Factory Method** é um padrão de projeto criacional que define uma interface para criação de objetos, permitindo que subclasses decidam qual classe concreta será instanciada.

Ao invés do código principal criar objetos diretamente utilizando:

```csharp
new EmailNotification();
````

o sistema utiliza fábricas responsáveis por criar os objetos:

```csharp
factory.CreateNotification();
```

Isso reduz o acoplamento entre as classes e melhora a escalabilidade da aplicação.

---

# 🏗️ Estrutura do Projeto

```text
NotificationSystem/
│
├── Interfaces/
│   └── INotification.cs
│
├── Products/
│   ├── EmailNotification.cs
│   └── SmsNotification.cs
│
├── Factories/
│   ├── NotificationFactory.cs
│   ├── EmailFactory.cs
│   └── SmsFactory.cs
│
├── Program.cs
├── NotificationSystem.csproj
├── README.md
└── .gitignore
```

---

# 📖 Explicação das Classes

## 🔹 INotification.cs

Interface responsável por definir o contrato das notificações.

Todas as notificações devem implementar o método:

```csharp
void Send(string message);
```

---

## 🔹 EmailNotification.cs

Classe concreta responsável pelo envio de notificações via E-mail.

---

## 🔹 SmsNotification.cs

Classe concreta responsável pelo envio de notificações via SMS.

---

## 🔹 NotificationFactory.cs

Classe abstrata responsável por definir o método Factory:

```csharp
CreateNotification()
```

Ela centraliza a lógica de criação dos objetos.

---

## 🔹 EmailFactory.cs

Fábrica concreta responsável por criar objetos do tipo:

```csharp
EmailNotification
```

---

## 🔹 SmsFactory.cs

Fábrica concreta responsável por criar objetos do tipo:

```csharp
SmsNotification
```

---

## 🔹 Program.cs

Classe principal da aplicação.

Responsável por executar a simulação e demonstrar o funcionamento do padrão Factory Method.

---

# 🚀 Funcionamento do Sistema

Ao executar o programa, o sistema cria diferentes tipos de notificações através das fábricas concretas.

O código cliente utiliza apenas as abstrações, sem conhecer diretamente as implementações concretas.

---

# ▶️ Exemplo de Execução

```bash
--- Sistema de Notificações (Factory Method) ---

[E-mail] Enviando mensagem: Olá! Seu relatório de ADS está pronto.

[SMS] Enviando mensagem via celular: Código de verificação: 4582

Execução finalizada. Pressione qualquer tecla para sair.
```

---

# 💡 Vantagens da Utilização do Factory Method

* Redução de acoplamento
* Maior organização do código
* Facilidade de manutenção
* Facilidade para adicionar novos tipos de notificações
* Melhor reutilização de código
* Aplicação do princípio Open/Closed do SOLID

---

# 🔮 Possíveis Expansões Futuras

O sistema pode ser facilmente expandido para suportar novos canais de comunicação, como:

* 📲 WhatsApp
* 🔔 Push Notification
* 💬 Telegram
* 📡 Discord
* 📨 Microsoft Teams

Sem necessidade de alterar o código principal da aplicação.

---

# 🛠️ Tecnologias Utilizadas

* C#
* .NET
* Console Application
* Programação Orientada a Objetos
* Design Patterns

---

# ▶️ Como Executar o Projeto

## ✅ Pré-requisitos

* .NET SDK instalado
* Visual Studio ou Visual Studio Code

---

## ✅ Clonar o Repositório

```bash
git clone <url-do-repositorio>
```

---

## ✅ Acessar a pasta do projeto

```bash
cd NotificationSystem
```

---

## ✅ Executar o projeto

```bash
dotnet run
```

---

# 👨‍💻 Autor

## Felipe de Oliveira Albuquerque

Projeto desenvolvido para fins acadêmicos na disciplina de Programação Orientada a Objetos / Design Patterns.

---

# 📌 Conclusão

A implementação demonstrou de forma prática como o padrão Factory Method pode ser utilizado para tornar aplicações mais flexíveis, organizadas e preparadas para futuras expansões.

O projeto conseguiu desacoplar a criação dos objetos da lógica principal do sistema, permitindo maior reutilização de código e melhor manutenção da aplicação.

---

# 📜 Licença

Projeto desenvolvido exclusivamente para fins educacionais.

```
```
