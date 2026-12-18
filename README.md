# Integração de Catálogo de Produtos

Integração desktop para sincronização de dados de catálogo entre banco local e ambiente remoto.

## Sobre o projeto

Ferramenta de sincronização destinada a manter informações de produtos e imagens disponíveis para um catálogo web.

## Funcionalidades

- Integração de bases SQL Server.
- Sincronização de informações de produtos entre ambientes.
- Transferência de imagens via FTP.
- Interface de configuração e acompanhamento do processo.

## Tecnologias

C# · .NET · Windows Forms · SQL Server · FTP

## Estrutura do projeto

- `Db.cs`: acesso ao banco de dados.
- `Ftp.cs`: transferência de arquivos.
- `FrmSettings.cs` e `App.config`: configurações.

## Como explorar

Abra a solução no Visual Studio, restaure as dependências e ajuste as conexões de banco e os parâmetros de FTP em ambiente de teste. Utilize credenciais específicas para desenvolvimento.

## Observações

Este repositório é uma versão de portfólio para demonstrar conhecimentos técnicos. Configurações de ambiente, credenciais e integrações externas devem ser preparadas localmente; não utilize dados de produção. A execução não foi validada nesta revisão de documentação.

## Autor

**Jean Paul Venicio Batinga** — Engenheiro de Computação (CEFET-MG) e desenvolvedor .NET.

[LinkedIn](https://www.linkedin.com/in/jean-paul-venicio-batinga/) · [GitHub](https://github.com/Jean-Paul-Gretred)
