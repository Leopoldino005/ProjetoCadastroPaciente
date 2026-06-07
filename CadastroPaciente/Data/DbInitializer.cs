using CadastroPaciente.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CadastroPaciente.Data
{
    public static class DbInitializer
    {
        public static void Seed(CadastroPacienteContext context)
        {
            context.Database.EnsureCreated();

            // VALIDAÇÃO: Se já houver vínculos na tabela ponte, o banco já está populado
            if (context.PacienteDoencas.Any())
                return;

            // 1. Criar as Doenças se não existirem
            var doencas = new List<Doenca>();
            if (!context.Doencas.Any())
            {
                doencas.AddRange(new[]
                {
                    new Doenca { Nome = "Diabetes Mellitus", CID = "E11", Descricao = "Distúrbio metabólico caracterizado por alta taxa de açúcar no sangue." },
                    new Doenca { Nome = "Hipertensão Arterial", CID = "I10", Descricao = "Condição médica crônica em que a pressão arterial nos vasos está continuamente elevada." },
                    new Doenca { Nome = "Asma Brônquica", CID = "J45", Descricao = "Doença inflamatória crônica das vias aéreas." },
                    new Doenca { Nome = "Ansiedade Generalizada", CID = "F41.1", Descricao = "Transtorno mental caracterizado por preocupação excessiva e persistente." },
                    new Doenca { Nome = "Anemia Ferropriva", CID = "D50", Descricao = "Diminuição das hemácias no sangue por falta de ferro." }
                });
                context.Doencas.AddRange(doencas);
                context.SaveChanges();
            }
            else
            {
                doencas = context.Doencas.ToList();
            }

            // 2. Criar os Pacientes se não existirem
            var pacientes = new List<Paciente>();
            if (!context.Pacientes.Any())
            {
                pacientes.AddRange(new[]
                {
                    new Paciente { Nome = "Carlos Silva", CPF = "11122233344", DataNascimento = new DateTime(1975, 5, 12), Telefone = "11999998888" },
                    new Paciente { Nome = "Ana Souza", CPF = "22233344455", DataNascimento = new DateTime(1988, 8, 24), Telefone = "11988887777" },
                    new Paciente { Nome = "Marcos Oliveira", CPF = "33344455566", DataNascimento = new DateTime(1962, 3, 15), Telefone = "21977776666" },
                    new Paciente { Nome = "Julia Costa", CPF = "44455566677", DataNascimento = new DateTime(1995, 11, 30), Telefone = "21966665555" },
                    new Paciente { Nome = "Roberto Santos", CPF = "55566677788", DataNascimento = new DateTime(1982, 1, 10), Telefone = "31955554444" },
                    new Paciente { Nome = "Fernanda Lima", CPF = "66677788899", DataNascimento = new DateTime(2001, 7, 19), Telefone = "31944443333" },
                    new Paciente { Nome = "Lucas Almeida", CPF = "77788899900", DataNascimento = new DateTime(1979, 9, 21), Telefone = "41933332222" },
                    new Paciente { Nome = "Amanda Rocha", CPF = "88899900011", DataNascimento = new DateTime(1991, 4, 13), Telefone = "41922221111" }
                });
                context.Pacientes.AddRange(pacientes);
                context.SaveChanges();
            }
            else
            {
                pacientes = context.Pacientes.ToList();
            }

            // 3. Gerar os Elos/Vínculos de forma randômica
            var vinculos = new List<PacienteDoenca>();
            var random = new Random();

            foreach (var paciente in pacientes)
            {
                int qtdDoencas = random.Next(1, 3);
                var doencasSorteadas = doencas.OrderBy(x => random.Next()).Take(qtdDoencas).ToList();

                foreach (var doenca in doencasSorteadas)
                {
                    vinculos.Add(new PacienteDoenca
                    {
                        PacienteId = paciente.Id,
                        DoencaId = doenca.Id
                    });
                }
            }

            context.PacienteDoencas.AddRange(vinculos);
            context.SaveChanges();
        }
    }
}