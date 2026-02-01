# Gerenciamento de Países (CRUD):

Este projeto foi desenvolvido por `João Ióshua Coelho Ramires` como um desafio técnico para aplicar conceitos fundamentais de Sistemas de Informação. Sou estudante e estou prestes a iniciar a 3ª fase do curso, e este projeto foca na criação de um CRUD funcional e persistente utilizando C#.

# Tecnologias:
- Linguagem: `C# (.NET)`;
- Interface: `Windows Forms`;
- Banco de Dados: `SQL Server (LocalDB)`.

# Funcionalidades:
- Cadastro, edição e exclusão de países;
- Listagem em tempo real com integração ao banco de dados.

# Como rodar o programa:
1. Certifique-se de ter o `SQL Server LocalDB` instalado.;
2. Abra o arquivo da solução (`.sln`) no Visual Studio;
3. O banco de dados `Database1.mdf` já está incluído no diretório do projeto para facilitar os testes;
4. Pressione `F5` para compilar e iniciar a aplicação.

# Observações de Uso:
- Exclusão: Para remover um registro, basta inserir o `Código` e o `Nome`;
- Edição: Para editar, é necessário informar o `Código` do país que deseja alterar;
- Validação: O sistema impede o cadastro de países com o mesmo código (chave primária);
- Exibição: É possível mostrar ou ocultar a tabela de dados a qualquer momento;
- Ordenação: Botão que permite organização da tabela conforme a preferência do usuário;
- Utilidade: Botão disponível para limpar todos os campos de entrada;
- As ordenações estão todas em ordem crescente.

*Projeto desenvolvido para fins de avaliação técnica e estudo de persistência de dados*