using ATIVIDADE.api;

Contato contato = new Contato("João", "99999-9999");

Agenda agenda = new Agenda(contato);

Console.WriteLine($"Nome: {agenda.Contato.Nome}");
Console.WriteLine($"Telefone: {agenda.Contato.Telefone}");

agenda.Contato = new Contato("Maria", "88888-8888");

Console.WriteLine($"Novo contato: {agenda.Contato.Nome}");
Console.WriteLine($"Telefone: {agenda.Contato.Telefone}");