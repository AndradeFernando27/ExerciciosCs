using System;
using System.Collections.Generic;
using static Program;

public class Program {
    //LONGE DE ESTAR FINALIZADO

    public class Produto
    {   
        public int CodigoProduto { get; set; }
        public string NomeProduto { get; set; }
        public string MarcaProduto { get; set; }
        public double PrecoProduto { get; set; }
        public bool FlgStatusProduto { get; set; }
    }

    public class FuncionalidesSistema()
    {
        public List<Produto> Produtos = new List<Produto>();

        public void CadastrarProduto(Produto produto)
        {

            Console.WriteLine("Cadastro de produto");
            Console.WriteLine("Digite o nome do produto:");
            produto.NomeProduto = Console.ReadLine();
            Console.WriteLine("Digite o preco do produto:");
            produto.PrecoProduto = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite a marca do produto:");
            produto.MarcaProduto = Console.ReadLine();
            Console.WriteLine("Digite o codigo do produto");
            produto.CodigoProduto = int.Parse(Console.ReadLine());
            Produtos.Add(produto);

            Console.WriteLine("Produto cadastrado com sucesso");

        }

        public void ExcluirProduto(Produto produto, int codigoExclusao)
        {   
            
            Console.WriteLine("Excluir produto");
            Console.WriteLine("Informe o codigo do produto a ser excluido");
            codigoExclusao = int.Parse(Console.ReadLine());

            if(codigoExclusao != produto.CodigoProduto) 
                Console.WriteLine("Produto nao encontrado");

            Produtos.Remove(produto);
            Console.WriteLine("Produto removido com sucesso");

        }
        public void ListarProdutos()
        {
            Console.WriteLine("Lista de produtos");
            foreach(var produto in Produtos)
            {
                Console.WriteLine($"Nome produto: {produto.NomeProduto} Preco: {produto.PrecoProduto} Marca: {produto.MarcaProduto}");
            }
        }

    }



    public static void Main()
    {
        int opcao = 0;
        FuncionalidesSistema funcionalidades = new FuncionalidesSistema();

        switch (opcao)
            {
            case 1: funcionalidades.CadastrarProduto(new Produto());
                break;
            case 2: funcionalidades.ListarProdutos();
                break;
            case 3: funcionalidades.ExcluirProduto();
                break;
            }


    }
}
