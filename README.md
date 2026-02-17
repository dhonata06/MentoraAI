MentoraAI 🚀
O MentoraAI é um ecossistema de mentoria potenciado por IA. O backend foi construído utilizando as tecnologias mais recentes do ecossistema Microsoft e uma estrutura de Boilerplate baseada em Clean Architecture para garantir escalabilidade e organização.

🛠️ Tecnologias e Especificações
Framework: .NET 9 (Versão mais recente)

Arquitetura: Boilerplate (Clean Architecture / DDD)

Linguagem: C# 13

ORM: Entity Framework Core

🏗️ Estrutura do Boilerplate
O projeto segue uma divisão rigorosa de responsabilidades conforme mapeado no arquivo de solução (MentoraAl.sln):

MentoraAl.Domínio: Onde reside o "coração" do sistema.

Entidades: Definições de User e Student.

ValueObjects: Regras complexas para tipos simples como Email.

Interfaces: Contratos de repositório (IUserRepository).

MentoraAl.Aplicação: Camada de orquestração.

UseCases: Lógica de execução como RegisterUserUseCase.

DTOs: Objetos de entrada e saída como RegisterUserDto.

MentoraAl.Infraestrutura: Implementação de detalhes técnicos.

Persistência: Configuração do banco de dados via MentoraAIDbContext.
