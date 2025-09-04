using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ATVD0309
{
    class Program
    {
        class Aluno
        {
            public string Nome { get; set; }
            public int Idade { get; set; }
            public double Nota{ get; set; }
            


            public Aluno (string nome, int idade, double nota)
            {
                Nome = nome;
                Idade = idade;
                Nota = nota;
            

            }
        }

        class AlunoView
        {
            public void MostrarAluno(Aluno a)
            {
                Console.WriteLine($"Nome: {a.Nome}");
                Console.WriteLine($"Idade: {a.Idade}");
                Console.WriteLine($"Nota: {a.Nota}");
              
            }


            public string perguntarNome()
            {
                Console.WriteLine("Digite o nome do aluno:");
                return Console.ReadLine();
            }

            public int perguntarIdade()
            {
                Console.WriteLine("Digite a idade do aluno: ");
                return int.Parse(Console.ReadLine());
            }

            public double perguntarNota()
            {
                double nota, soma=0;
                for (int i = 0; i <=3; i++)
                {
                Console.WriteLine("Digite a nota do aluno : ");
                nota = double.Parse(Console.ReadLine());
                soma = soma + nota;
                }

                return soma/4;
            }

           
        }

        class AlunoController 
        {
            private AlunoView view = new AlunoView();

            public void Executar() 
            {
                string nome = view.perguntarNome();
                int idade = view.perguntarIdade();
                double nota = view.perguntarNota();
               


                Aluno aluno = new Aluno(nome, idade, nota);

                view.MostrarAluno(aluno);
            }
        }

        static void Main(string[] args)
        {
            AlunoController controller = new AlunoController();

            controller.Executar();
            
        }
    }
}
