using cereal.Models;
using Newtonsoft.Json;
using System.Globalization;

string conteudoArquivo = File.ReadAllText("venda.json");

List<Venda> vendas = JsonConvert.DeserializeObject<List<Venda>>(conteudoArquivo);

foreach (var venda in vendas)
{
    Console.WriteLine($"Id: {venda.Id}, Produto: {venda.Produto}, " +
        $"Preço: {venda.Preco.ToString("C")}, Data: {venda.Date.ToString("dd/MM/yyyy HH:mm")}");
}




//Venda v1 = new Venda(1, "Material escolar", 25.00M); 

//Venda v2 = new Venda(2, "Material de escritório", 50.00M);

//vendas.Add(v1);
//vendas.Add(v2); 

//string serializado = JsonConvert.SerializeObject(vendas, Formatting.Indented);

//File.WriteAllText("venda.json", serializado);

//Console.WriteLine(serializado);

