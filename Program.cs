using desafio_POO_20_05.Models;
Console.Clear();

// Aluno aluno = new Aluno();
// aluno.Nome = "Gabriel";
// aluno.Idade = 17;
// aluno.NotaFinal = 10;

// Professor professor = new Professor();
// professor.Nome = "Flexa";
// professor.Salario = 1500;

// Diretor diretor = new Diretor();
// diretor.Nome = "Elvis";
// diretor.Salario = 112541563523;

// aluno.Apresentar();
// professor.Apresentar();
// diretor.Apresentar();





// Gerente gerente = new Gerente(150000);
// Desenvolvedor desenvolvedor = new Desenvolvedor(10000);
// Estagiario estagiario = new Estagiario(1500);

// List<Funcionario> listaFuncionarios = new List<Funcionario>();
// listaFuncionarios.Add(gerente);
// listaFuncionarios.Add(desenvolvedor);
// listaFuncionarios.Add(estagiario);

// foreach (var item in listaFuncionarios)
// {
//     Console.WriteLine($"Cargo: {item.GetType().Name} - Salário: R${item.Salario:F2} - Salário com {item.Bonus}% de Bônus: R${item.Salario + item.Bonus:F2}");
// }





// ContaCorrente contaCorrente = new ContaCorrente();
// ContaPoupanca contaPoupanca = new ContaPoupanca();

// contaCorrente.Depositar(1500);
// contaPoupanca.Depositar(1500);
// contaPoupanca.RendimentoMensal();
// contaCorrente.ExibirSaldo();
// contaPoupanca.ExibirSaldo();

// contaCorrente.Sacar(500);
// contaPoupanca.Sacar(500);
// contaPoupanca.RendimentoMensal();
// contaCorrente.ExibirSaldo();
// contaPoupanca.ExibirSaldo();

// contaPoupanca.RendimentoMensal();
// contaCorrente.ExibirSaldo();
// contaPoupanca.ExibirSaldo();




// Guerreiro guerreiro = new Guerreiro("Guerreiro", 25);
// Mago mago = new Mago("Mago", 30, 100);
// Arqueiro arqueiro = new Arqueiro("Arqueiro", 10, 150);

// Personagem atacante = guerreiro;
// Personagem alvo = mago;

// while (true)
// {
//     if (alvo.Vida <= 0)
//     {
//         Console.WriteLine($"{alvo.Nome} derrotado por {atacante.Nome}.");
//         break;
//     }

//     Console.WriteLine($@"Nome: {guerreiro.Nome} - Vida: {guerreiro.Vida} - Ataque: {guerreiro.Ataque}
// Nome: {mago.Nome} - Vida: {mago.Vida} - Ataque: {mago.Ataque}
// Nome: {arqueiro.Nome} - Vida: {arqueiro.Vida} - Ataque: {arqueiro.Ataque}");

//     Thread.Sleep(2000);

//     atacante.Atacar(alvo);
//     Console.WriteLine("");
//     Console.WriteLine($"{atacante.Nome} atacou {alvo.Nome}");
// }




// PedidoNormal pedidoNormal = new PedidoNormal(150);
// PedidoExpresso pedidoExpresso = new PedidoExpresso(250);
// PedidoInternacional pedidoInternacional = new PedidoInternacional(550);

// Console.WriteLine($@"Tipo: {pedidoNormal.GetType().Name} - Valor: R${pedidoNormal.ValorTotal} - Entrega: R${pedidoNormal.Entrega} - Valor Total: R${pedidoNormal.CalcularEntrega()}
// Tipo: {pedidoExpresso.GetType().Name} - Valor: R${pedidoExpresso.ValorTotal} - Entrega: R${pedidoExpresso.Entrega} - Valor Total: R${pedidoExpresso.CalcularEntrega()}
// Tipo: {pedidoInternacional.GetType().Name} - Valor: R${pedidoInternacional.ValorTotal} - Entrega: R${pedidoInternacional.Entrega} - Valor Total: R${pedidoInternacional.CalcularEntrega()}");