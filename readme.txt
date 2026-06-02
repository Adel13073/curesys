CureSys - Sistema de Gestão Clínica (Módulo Paciente)
O CureSys é uma aplicação desktop desenvolvida em C# Windows Forms focada na gestão de serviços clínicos e na interação com o paciente. Este projeto foi inicialmente desenvolvido como parte de uma avaliação prática de Programação e Bases de Dados, tendo como objetivo principal simular o fluxo de atendimento, marcação de consultas e emissão de prescrições médicas de uma clínica. 
Nota de Desenvolvimento: A versão original 100% funcional foi perdida. O repositório atual contém a estrutura base de interfaces (UI), menus e navegação do sistema. O projeto está a ser reestruturado e atualizado para recuperar e expandir todas as funcionalidades de back-end e persistência de dados. 
Funcionalidades Atuais (Estrutura de Interface)
O formulário principal do paciente inclui uma barra de menus interativa com acesso às seguintes áreas: 
Prescrição Médica: Atalhos para visualização e emissão de Ficha de Exames e Receitas. 
Marcação: Interface preparada para o agendamento e controlo de consultas. 
Fale Connosco: Canal direto de suporte ao utilizador com informações de contacto integradas (E-mail, Telefone e Web). 
Controlo de Acesso: Opção de Login Out para encerramento de sessão seguro. 
Tecnologias Utilizadas
Linguagem: C# (.NET Framework / .NET Core) 
Interface Gráfica: Windows Forms (WinForms) 
IDE Recomendada: Visual Studio 2022
Próximos Passos (Roadmap de Melhorias)
Como este projeto faz parte do meu portfólio de evolução técnica, as seguintes melhorias estão planeadas para as próximas versões:
[ ] Modelagem da Base de Dados: Criação do esquema SQL para gerir as tabelas de Pacientes, Consultas, Médicos e Prescrições.
[ ] Camada de Persistência (BD): Integração com banco de dados (SQL Server ou MySQL) utilizando ADO.NET ou Entity Framework.
[ ] Arquitetura em Camadas: Refatoração do código para separar a Interface (UI) da Lógica de Negócio (BLL) e Acesso a Dados (DAL).
[ ] Sistema de Login Real: Implementar validação de utilizadores com senhas criptografadas na base de dados.
[ ] Modernização da UI: Substituição de componentes nativos por um design mais moderno e responsivo.
Como Executar o Projeto (Desenvolvimento)
1.Faça o clone do repositório utilizando o terminal do Git (substitua pelo link do seu GitHub):
git clone https://github.com/SEU_UTILIZADOR/NOME_DO_REPOSITORIO.git
2.Abra o ficheiro da solução (.sln) no Visual Studio.
3.Certifique-se de que todas as dependências do WinForms estão carregadas corretamente. 
4.Execute o projeto pressionando F5 ou clicando em Start/Iniciar.
Licença
Este projeto é de caráter puramente educacional e está livre para fins de estudo e modificação.

Aviso Importante: Este projeto não está 100% funcional no momento. A versão original que continha toda a lógica de negócio e integração operacional foi perdida. O código disponibilizado neste repositório representa a estrutura de interface (UI), a navegação básica entre menus e o esqueleto inicial do sistema. 
O projeto foi publicado neste estado para servir como base de portfólio, demonstrando a evolução do desenvolvimento de software à medida que as funcionalidades em falta forem sendo reconstruídas e melhoradas.

