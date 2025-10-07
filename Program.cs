using System;

var estacionamento = new Estacionamento();
int opcao = -1;

while (opcao != 0){
    Console.WriteLine("Escolha uma opção: \n 1) adicionar carro \n 2) retirar carro \n 3) listar carros \n 0) sair");
    var input = Console.ReadLine();
    if (!int.TryParse(input, out opcao)){
        Console.WriteLine("Opção inválida.");
        continue;
    }

    switch (opcao){
        case 1:
            Console.Write("Nome: ");
            var nomeAdd = Console.ReadLine();
            Console.Write("Placa (formato XXX-0X00): ");
            var placaAdd = Console.ReadLine();
            try{
                estacionamento.Nome = nomeAdd;
                estacionamento.Placa = placaAdd; 
                Console.WriteLine($"Carro {estacionamento.Nome} adicionado com placa {estacionamento.Placa}");
            }catch (ArgumentException ex){
                Console.WriteLine(ex.Message);
            }
            break;
        case 2:
            Console.Write("Placa (formato XXX-0X00): ");
            var placaRet = Console.ReadLine();
            estacionamento.retirarCarro(placaRet);
            break;
        case 3:
            estacionamento.listarCarros();
            break;
        case 0:
            break;
        default:
            Console.WriteLine("Opção inválida.");
            break;
    }
}
